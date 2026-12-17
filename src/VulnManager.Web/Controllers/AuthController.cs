using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.Auth.Dto;
using VulnManager.Web.Services;

namespace VulnManager.Web.Controllers;

// Controller responsavel pelo fluxo de login, cadastro de novas contas e logout
public class AuthController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly AuditLogService _auditLog;

    public AuthController(
        AppDbContext context,
        PasswordService passwordService,
        AuditLogService auditLog)
    {
        _context = context;
        _passwordService = passwordService;
        _auditLog = auditLog;
    }

    // Abre a tela de login (se ja estiver logado manda direto pra Home)
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginDto { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var emailNormalizado = model.Email.Trim().ToLowerInvariant();
        var usuario = await _context.Usuarios
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

        if (usuario is null || !usuario.Ativo || !_passwordService.VerifyPassword(usuario, model.Senha))
        {
            ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos, ou conta desativada.");
            return View(model);
        }

        await SignInUsuarioAsync(usuario);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new RegisterDto());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var emailNormalizado = model.Email.Trim().ToLowerInvariant();
        var exists = await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == emailNormalizado);
        if (exists)
        {
            ModelState.AddModelError(nameof(model.Email), "Já existe um usuário cadastrado com este e-mail.");
            return View(model);
        }

        // Auto-cadastro recebe o perfil padrão "Usuário" (menor privilégio)
        var perfilUsuario = await _context.Perfis
            .FirstOrDefaultAsync(p => p.Nome == RoleNames.Usuario)
            ?? await _context.Perfis.OrderByDescending(p => p.IdPerfil).FirstAsync();

        var novoUsuario = new Usuario
        {
            Nome = model.Nome.Trim(),
            Email = emailNormalizado,
            IdPerfil = perfilUsuario.IdPerfil,
            Perfil = perfilUsuario,
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };
        novoUsuario.Senha = _passwordService.HashPassword(novoUsuario, model.Senha);

        _context.Usuarios.Add(novoUsuario);
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            novoUsuario.IdUsuario,
            "usuarios",
            TipoAcaoAuditoria.INSERT,
            $"Auto-cadastro realizado pelo usuário '{novoUsuario.Nome}' ({novoUsuario.Email}) com perfil '{perfilUsuario.Nome}'. Termo de Uso e Consentimento (LGPD) aceito.");

        await SignInUsuarioAsync(novoUsuario);
        TempData["SuccessMessage"] = "Cadastro realizado com sucesso! Bem-vindo(a).";
        return RedirectToAction("MeusDados", "Lgpd");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private async Task SignInUsuarioAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Perfil.Nome)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }
}
