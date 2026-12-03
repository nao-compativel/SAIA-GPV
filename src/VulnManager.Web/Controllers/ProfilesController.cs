using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.Auth.Dto;
using VulnManager.Web.Services;

namespace VulnManager.Web.Controllers;

// Gerenciamento de perfis de acesso (so o Administrador consegue criar, editar ou remover)
[Authorize(Policy = PolicyNames.GerenciarPerfis)]
public class ProfilesController : Controller
{
    private readonly AppDbContext _context;
    private readonly AuditLogService _auditLog;

    public ProfilesController(AppDbContext context, AuditLogService auditLog)
    {
        _context = context;
        _auditLog = auditLog;
    }

    public async Task<IActionResult> Index()
    {
        var perfis = await _context.Perfis
            .Include(p => p.Usuarios)
            .OrderBy(p => p.IdPerfil)
            .ToListAsync();

        return View(perfis);
    }

    public IActionResult Create()
    {
        return View(new PerfilFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PerfilFormDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var nome = model.Nome.Trim();
        if (await _context.Perfis.AnyAsync(p => p.Nome.ToLower() == nome.ToLower()))
        {
            ModelState.AddModelError(nameof(model.Nome), "Já existe um perfil com este nome.");
            return View(model);
        }

        var perfil = new Perfil
        {
            Nome = nome,
            Descricao = model.Descricao?.Trim()
        };

        _context.Perfis.Add(perfil);
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "perfis",
            TipoAcaoAuditoria.INSERT,
            $"Perfil '{perfil.Nome}' criado.");

        TempData["SuccessMessage"] = "Perfil criado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var perfil = await _context.Perfis.FindAsync(id);
        if (perfil is null)
            return NotFound();

        return View(new PerfilFormDto
        {
            IdPerfil = perfil.IdPerfil,
            Nome = perfil.Nome,
            Descricao = perfil.Descricao
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PerfilFormDto model)
    {
        if (id != model.IdPerfil)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var perfil = await _context.Perfis.FindAsync(id);
        if (perfil is null)
            return NotFound();

        perfil.Nome = model.Nome.Trim();
        perfil.Descricao = model.Descricao?.Trim();
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "perfis",
            TipoAcaoAuditoria.UPDATE,
            $"Perfil #{perfil.IdPerfil} ('{perfil.Nome}') atualizado.");

        TempData["SuccessMessage"] = "Perfil atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var perfil = await _context.Perfis
            .Include(p => p.Usuarios)
            .FirstOrDefaultAsync(p => p.IdPerfil == id);

        if (perfil is null)
            return NotFound();

        if (perfil.Usuarios.Any())
        {
            TempData["ErrorMessage"] = "Não é possível remover um perfil que possui usuários vinculados.";
            return RedirectToAction(nameof(Index));
        }

        _context.Perfis.Remove(perfil);
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "perfis",
            TipoAcaoAuditoria.DELETE,
            $"Perfil #{perfil.IdPerfil} ('{perfil.Nome}') removido.");

        TempData["SuccessMessage"] = "Perfil removido com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
