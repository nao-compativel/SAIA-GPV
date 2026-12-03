using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.Assets.Dto;
using VulnManager.Web.Services;

namespace VulnManager.Web.Controllers;

// Modulo de Ativos (Semana 04): cadastro e edicao de servidores/maquinas com log automatico na tabela historico_alteracoes
[Authorize(Policy = PolicyNames.GerenciarAtivos)]
public class AssetsController : Controller
{
    private readonly AppDbContext _context;
    private readonly AuditLogService _auditLog;

    public AssetsController(AppDbContext context, AuditLogService auditLog)
    {
        _context = context;
        _auditLog = auditLog;
    }

    // Lista os ativos cadastrados permitindo filtrar por texto, criticidade e nivel de exposicao
    public async Task<IActionResult> Index(string? busca, CriticidadeAtivo? criticidade, NivelExposicaoAtivo? exposicao)
    {
        var query = _context.Ativos
            .Include(a => a.Responsavel)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            query = query.Where(a =>
                a.Nome.ToLower().Contains(termo) ||
                (a.EnderecoIp != null && a.EnderecoIp.ToLower().Contains(termo)) ||
                (a.Servico != null && a.Servico.ToLower().Contains(termo)) ||
                (a.SistemaOperacional != null && a.SistemaOperacional.ToLower().Contains(termo)));
        }

        if (criticidade.HasValue)
            query = query.Where(a => a.Criticidade == criticidade.Value);

        if (exposicao.HasValue)
            query = query.Where(a => a.NivelExposicao == exposicao.Value);

        ViewBag.Busca = busca;
        ViewBag.Criticidade = criticidade;
        ViewBag.Exposicao = exposicao;

        var ativos = await query
            .OrderByDescending(a => a.DataCadastro)
            .ToListAsync();

        return View(ativos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var ativo = await _context.Ativos
            .Include(a => a.Responsavel)
            .FirstOrDefaultAsync(a => a.IdAtivo == id);

        if (ativo is null)
            return NotFound();

        return View(ativo);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarResponsaveisAsync();
        return View(new AtivoFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AtivoFormDto model)
    {
        if (!ModelState.IsValid)
        {
            await CarregarResponsaveisAsync(model.ResponsavelId);
            return View(model);
        }

        var ativo = new Ativo
        {
            Nome = model.Nome.Trim(),
            Tipo = model.Tipo.Trim(),
            SistemaOperacional = model.SistemaOperacional?.Trim(),
            EnderecoIp = model.EnderecoIp?.Trim(),
            Fabricante = model.Fabricante?.Trim(),
            Modelo = model.Modelo?.Trim(),
            Criticidade = model.Criticidade,
            NivelExposicao = model.NivelExposicao,
            Servico = model.Servico?.Trim(),
            ResponsavelId = model.ResponsavelId,
            AtivoStatus = model.AtivoStatus,
            DataCadastro = DateTime.UtcNow
        };

        _context.Ativos.Add(ativo);
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "ativos",
            TipoAcaoAuditoria.INSERT,
            $"Ativo #{ativo.IdAtivo} '{ativo.Nome}' ({ativo.Tipo}) cadastrado — Criticidade: {ativo.Criticidade}, Exposição: {ativo.NivelExposicao}, Serviço: {ativo.Servico ?? "N/A"}, IP: {ativo.EnderecoIp ?? "N/A"}.");

        TempData["SuccessMessage"] = $"Ativo '{ativo.Nome}' cadastrado com sucesso e registrado no histórico de alterações.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ativo = await _context.Ativos.FindAsync(id);
        if (ativo is null)
            return NotFound();

        await CarregarResponsaveisAsync(ativo.ResponsavelId);

        return View(new AtivoFormDto
        {
            IdAtivo = ativo.IdAtivo,
            Nome = ativo.Nome,
            Tipo = ativo.Tipo,
            SistemaOperacional = ativo.SistemaOperacional,
            EnderecoIp = ativo.EnderecoIp,
            Fabricante = ativo.Fabricante,
            Modelo = ativo.Modelo,
            Criticidade = ativo.Criticidade,
            NivelExposicao = ativo.NivelExposicao,
            Servico = ativo.Servico,
            ResponsavelId = ativo.ResponsavelId,
            AtivoStatus = ativo.AtivoStatus
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AtivoFormDto model)
    {
        if (id != model.IdAtivo)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await CarregarResponsaveisAsync(model.ResponsavelId);
            return View(model);
        }

        var ativo = await _context.Ativos.FindAsync(id);
        if (ativo is null)
            return NotFound();

        // Compara o valor antigo com o novo pra gravar certinho o que mudou no historico
        var mudancas = new List<string>();
        void RegistrarMudanca(string campo, string? antes, string? depois)
        {
            if (!string.Equals(antes ?? "", depois ?? "", StringComparison.Ordinal))
                mudancas.Add($"{campo}: '{antes ?? "-"}' → '{depois ?? "-"}'");
        }

        RegistrarMudanca("Nome", ativo.Nome, model.Nome.Trim());
        RegistrarMudanca("Tipo", ativo.Tipo, model.Tipo.Trim());
        RegistrarMudanca("SO", ativo.SistemaOperacional, model.SistemaOperacional?.Trim());
        RegistrarMudanca("IP", ativo.EnderecoIp, model.EnderecoIp?.Trim());
        RegistrarMudanca("Criticidade", ativo.Criticidade.ToString(), model.Criticidade.ToString());
        RegistrarMudanca("Exposição", ativo.NivelExposicao.ToString(), model.NivelExposicao.ToString());
        RegistrarMudanca("Serviço", ativo.Servico, model.Servico?.Trim());
        RegistrarMudanca("Ativo", ativo.AtivoStatus.ToString(), model.AtivoStatus.ToString());

        ativo.Nome = model.Nome.Trim();
        ativo.Tipo = model.Tipo.Trim();
        ativo.SistemaOperacional = model.SistemaOperacional?.Trim();
        ativo.EnderecoIp = model.EnderecoIp?.Trim();
        ativo.Fabricante = model.Fabricante?.Trim();
        ativo.Modelo = model.Modelo?.Trim();
        ativo.Criticidade = model.Criticidade;
        ativo.NivelExposicao = model.NivelExposicao;
        ativo.Servico = model.Servico?.Trim();
        ativo.ResponsavelId = model.ResponsavelId;
        ativo.AtivoStatus = model.AtivoStatus;

        await _context.SaveChangesAsync();

        var resumo = mudancas.Count > 0
            ? string.Join("; ", mudancas)
            : "Atualização salva sem alteração nos campos monitorados.";

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "ativos",
            TipoAcaoAuditoria.UPDATE,
            $"Ativo #{ativo.IdAtivo} '{ativo.Nome}' editado. Alterações: {resumo}");

        TempData["SuccessMessage"] = $"Ativo '{ativo.Nome}' atualizado e registrado no histórico de alterações.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var ativo = await _context.Ativos.FindAsync(id);
        if (ativo is null)
            return NotFound();

        ativo.AtivoStatus = !ativo.AtivoStatus;
        await _context.SaveChangesAsync();

        var statusTexto = ativo.AtivoStatus ? "reativado" : "desativado";
        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "ativos",
            TipoAcaoAuditoria.UPDATE,
            $"Ativo #{ativo.IdAtivo} '{ativo.Nome}' foi {statusTexto}.");

        TempData["SuccessMessage"] = $"Ativo '{ativo.Nome}' {statusTexto} com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ativo = await _context.Ativos.FindAsync(id);
        if (ativo is null)
            return NotFound();

        var nome = ativo.Nome;
        _context.Ativos.Remove(ativo);
        await _context.SaveChangesAsync();

        await _auditLog.RegistrarAsync(
            User.GetUserId(),
            "ativos",
            TipoAcaoAuditoria.DELETE,
            $"Ativo #{id} '{nome}' removido permanentemente do inventário.");

        TempData["SuccessMessage"] = $"Ativo '{nome}' removido e log gravado no histórico.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarResponsaveisAsync(int? selecionado = null)
    {
        var usuarios = await _context.Usuarios
            .Where(u => u.Ativo)
            .OrderBy(u => u.Nome)
            .ToListAsync();

        ViewBag.Responsaveis = new SelectList(usuarios, nameof(Usuario.IdUsuario), nameof(Usuario.Nome), selecionado);
    }
}
