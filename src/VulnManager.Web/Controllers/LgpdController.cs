using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Services;

namespace VulnManager.Web.Controllers;

/// <summary>
/// Módulo de Conformidade LGPD (Art. 14): disponibiliza ao titular acesso imediato
/// aos seus próprios dados pessoais tratados pelo sistema, sem necessidade de solicitação ao administrador.
/// </summary>
[Authorize(Policy = PolicyNames.ConsultarPropriosDados)]
public class LgpdController : Controller
{
    private readonly AppDbContext _context;

    public LgpdController(AppDbContext context)
    {
        _context = context;
    }

    // Busca os dados do proprio usuario logado (usando o ID salvo no cookie de sessao)
    [HttpGet]
    public async Task<IActionResult> MeusDados()
    {
        var userId = User.GetUserId();
        var usuario = await _context.Usuarios
            .Include(u => u.Perfil)
            .Include(u => u.AtivosResponsaveis)
            .Include(u => u.HistoricoAlteracoes.OrderByDescending(h => h.DataAlteracao).Take(20))
            .FirstOrDefaultAsync(u => u.IdUsuario == userId);

        if (usuario is null)
            return NotFound();

        return View(usuario);
    }

    [HttpGet]
    public async Task<IActionResult> ExportarJson()
    {
        var userId = User.GetUserId();
        var usuario = await _context.Usuarios
            .Include(u => u.Perfil)
            .Include(u => u.AtivosResponsaveis)
            .Include(u => u.HistoricoAlteracoes.OrderByDescending(h => h.DataAlteracao))
            .FirstOrDefaultAsync(u => u.IdUsuario == userId);

        if (usuario is null)
            return NotFound();

        var payload = new
        {
            base_legal = "LGPD — Art. 14 (Direito de acesso do titular aos seus dados pessoais)",
            data_exportacao_utc = DateTime.UtcNow,
            titular = new
            {
                usuario.IdUsuario,
                usuario.Nome,
                usuario.Email,
                Perfil = usuario.Perfil.Nome,
                DescricaoPerfil = usuario.Perfil.Descricao,
                usuario.Ativo,
                usuario.DataCadastro
            },
            ativos_sob_responsabilidade = usuario.AtivosResponsaveis.Select(a => new
            {
                a.IdAtivo,
                a.Nome,
                a.Tipo,
                a.Servico,
                a.EnderecoIp
            }),
            ultimos_logs_auditoria = usuario.HistoricoAlteracoes.Select(h => new
            {
                h.IdHistorico,
                h.TabelaAlterada,
                TipoAcao = h.TipoAcao.ToString(),
                h.Descricao,
                h.DataAlteracao
            })
        };

        var json = System.Text.Json.JsonSerializer.Serialize(
            payload,
            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return File(bytes, "application/json", $"meus-dados-lgpd-{usuario.IdUsuario}.json");
    }
}
