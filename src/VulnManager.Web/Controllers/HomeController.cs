using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Controllers;

// Painel inicial da aplicacao: carrega os contadores basicos e as 5 alteracoes mais recentes
[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalAtivos = await _context.Ativos.CountAsync();
        ViewBag.AtivosCriticos = await _context.Ativos.CountAsync(a => a.Criticidade == CriticidadeAtivo.CRITICA && a.AtivoStatus);
        ViewBag.AtivosExpostosInternet = await _context.Ativos.CountAsync(a => a.NivelExposicao == NivelExposicaoAtivo.INTERNET && a.AtivoStatus);
        ViewBag.TotalUsuarios = await _context.Usuarios.CountAsync();
        ViewBag.TotalLogs = await _context.HistoricoAlteracoes.CountAsync();
        ViewBag.UltimosLogs = await _context.HistoricoAlteracoes
            .Include(h => h.Usuario)
            .OrderByDescending(h => h.DataAlteracao)
            .Take(5)
            .ToListAsync();

        return View();
    }
}
