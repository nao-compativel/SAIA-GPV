using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.Auth.Dto;
using VulnManager.Web.Services;

namespace VulnManager.Web.Controllers;

// CRUD completo de usuarios (restrito ao perfil Administrador conforme tabela de permissoes)
[Authorize(Policy = PolicyNames.GerenciarUsuarios)]
public class UsersController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly AuditLogService _auditLog;

    public UsersController(
        AppDbContext context,
        PasswordService passwordService,
        AuditLogService auditLog)
    {
        _context = context;
        _passwordService = passwordService;
        _auditLog = auditLog;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.Perfil)
            .OrderBy(u => u.Nome)
            .ToListAsync();

        return View(usuarios);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarPerfisAsync();
        return View(new UsuarioFormDto { Ativo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioFormDto model)
    {
        if (string.IsNullOrWhiteSpace(model.Senha))
            ModelState.AddModelError(nameof(model.Senha), "Informe uma senha inicial para o usuário.");

        if (!ModelState.IsValid)
        {
            await CarregarPerfisAsync(model.IdPerfil);
            return View(model);
        }

        var emailNormalizado = model.Email.Trim().ToLowerInvariant();
        if (await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == emailNormalizado))
        {
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está em uso.");
            await CarregarPerfisAsync(model.IdPerfil);
            return View(model);
        }

        var usuario = new Usuario
        {
            Nome = model.Nome.Trim(),
            Email = emailNormalizado,
            IdPerfil = model.IdPerfil,
            Ativo = model.Ativo,
            DataCadastro = DateTime.UtcNow
        };
        usuario.Senha = _passwordService.HashPassword(usuario, model.Senha!);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "usuarios",
            TipoAcaoAuditoria.INSERT,
            $"Usuário #{usuario.IdUsuario} ('{usuario.Nome}') ({usuario.Email}) cadastrado pelo administrador.");

        TempData["SuccessMessage"] = "Usuário cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null)
            return NotFound();

        await CarregarPerfisAsync(usuario.IdPerfil);
        return View(new UsuarioFormDto
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
            IdPerfil = usuario.IdPerfil,
            Ativo = usuario.Ativo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UsuarioFormDto model)
    {
        if (id != model.IdUsuario)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await CarregarPerfisAsync(model.IdPerfil);
            return View(model);
        }

        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null)
            return NotFound();

        var emailNormalizado = model.Email.Trim().ToLowerInvariant();
        if (await _context.Usuarios.AnyAsync(u => u.IdUsuario != id && u.Email.ToLower() == emailNormalizado))
        {
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está em uso por outro usuário.");
            await CarregarPerfisAsync(model.IdPerfil);
            return View(model);
        }

        usuario.Nome = model.Nome.Trim();
        usuario.Email = emailNormalizado;
        usuario.IdPerfil = model.IdPerfil;
        usuario.Ativo = model.Ativo;

        if (!string.IsNullOrWhiteSpace(model.Senha))
            usuario.Senha = _passwordService.HashPassword(usuario, model.Senha);

        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "usuarios",
            TipoAcaoAuditoria.UPDATE,
            $"Usuário #{usuario.IdUsuario} ('{usuario.Nome}') atualizado. Ativo={usuario.Ativo}, IdPerfil={usuario.IdPerfil}.");

        TempData["SuccessMessage"] = "Usuário atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null)
            return NotFound();

        if (usuario.IdUsuario == User.GetUserId())
        {
            TempData["ErrorMessage"] = "Você não pode desativar sua própria conta.";
            return RedirectToAction(nameof(Index));
        }

        usuario.Ativo = !usuario.Ativo;
        await _context.SaveChangesAsync();

        var acaoTexto = usuario.Ativo ? "reativado" : "desativado";
        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "usuarios",
            TipoAcaoAuditoria.UPDATE,
            $"Usuário #{usuario.IdUsuario} ('{usuario.Nome}') foi {acaoTexto}.");

        TempData["SuccessMessage"] = $"Usuário {acaoTexto} com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarPerfisAsync(int? selecionado = null)
    {
        var perfis = await _context.Perfis.OrderBy(p => p.Nome).ToListAsync();
        ViewBag.Perfis = new SelectList(perfis, nameof(Perfil.IdPerfil), nameof(Perfil.Nome), selecionado);
    }
}
