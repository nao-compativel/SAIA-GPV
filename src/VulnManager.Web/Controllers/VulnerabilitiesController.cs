using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.NvdSync.Queues;
using VulnManager.Web.Modules.NvdSync.Services;
using VulnManager.Web.Services;

namespace VulnManager.Web.Controllers;

[Authorize(Policy = PolicyNames.SincronizarCves)]
public class VulnerabilitiesController : Controller
{
    private readonly AppDbContext _context;
    private readonly INvdSyncQueue _syncQueue;
    private readonly NvdSyncStatusTracker _statusTracker;

    public VulnerabilitiesController(
        AppDbContext context,
        INvdSyncQueue syncQueue,
        NvdSyncStatusTracker statusTracker)
    {
        _context = context;
        _syncQueue = syncQueue;
        _statusTracker = statusTracker;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busca, CvssBaseSeverity? severidade)
    {
        var query = _context.Vulnerabilidades
            .Include(v => v.VersoesAfetadas)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            query = query.Where(v =>
                v.CveId.ToLower().Contains(termo) ||
                (v.CweId != null && v.CweId.ToLower().Contains(termo)) ||
                (v.Description != null && v.Description.ToLower().Contains(termo)));
        }

        if (severidade.HasValue)
            query = query.Where(v => v.CvssBaseSeverity == severidade.Value);

        ViewBag.Busca = busca;
        ViewBag.Severidade = severidade;
        ViewBag.SyncStatus = _statusTracker.ObterSnapshot();

        var itens = await query
            .OrderByDescending(v => v.CvssBaseScore)
            .ThenByDescending(v => v.DataSincronizacao)
            .Take(100)
            .ToListAsync();

        return View(itens);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var vuln = await _context.Vulnerabilidades
            .Include(v => v.VersoesAfetadas)
            .FirstOrDefaultAsync(v => v.IdVulnerabilidade == id);

        if (vuln is null)
            return NotFound();

        return View(vuln);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sincronizar(string? cveId, string? keywordSearch, int resultsPerPage = 20)
    {
        var request = new NvdSyncRequest
        {
            CveId = string.IsNullOrWhiteSpace(cveId) ? null : cveId.Trim(),
            KeywordSearch = string.IsNullOrWhiteSpace(keywordSearch) ? null : keywordSearch.Trim(),
            ResultsPerPage = Math.Clamp(resultsPerPage, 1, 100),
            RequestedByUserId = User.GetUserId()
        };

        await _syncQueue.EnqueueSyncAsync(request);

        TempData["SuccessMessage"] = !string.IsNullOrWhiteSpace(request.CveId)
            ? $"Sincronização da {request.CveId.ToUpperInvariant()} enfileirada em segundo plano. Atualize a página em alguns instantes."
            : "Sincronização com as APIs NVD e CWE enfileirada em segundo plano. Atualize a página em alguns instantes.";

        return RedirectToAction(nameof(Index));
    }
}
