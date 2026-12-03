using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Controllers;

// Tela de auditoria: mostra os ultimos 200 registros salvos automaticamente em historico_alteracoes
[Authorize(Policy = PolicyNames.GerenciarAtivos)]
public class AuditHistoryController : Controller
{
    private readonly AppDbContext _context;

    public AuditHistoryController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? tabela, TipoAcaoAuditoria? acao)
    {
        var query = _context.HistoricoAlteracoes
            .Include(h => h.Usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tabela))
            query = query.Where(h => h.TabelaAlterada == tabela);

        if (acao.HasValue)
            query = query.Where(h => h.TipoAcao == acao.Value);

        ViewBag.Tabela = tabela;
        ViewBag.Acao = acao;
        ViewBag.TabelasDisponiveis = await _context.HistoricoAlteracoes
            .Select(h => h.TabelaAlterada)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();

        var historico = await query
            .OrderByDescending(h => h.DataAlteracao)
            .Take(200)
            .ToListAsync();

        return View(historico);
    }
}
