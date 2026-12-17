using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.Lgpd.Dto;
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

    // Termo de Uso e Consentimento (LGPD) acessivel publicamente antes e depois do cadastro
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Termos()
    {
        return View();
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

        ViewBag.AtualizacoesConta = await ObterAtualizacoesUsuarioAsync(usuario);
        return View(usuario);
    }

    // Relatorio LGPD com todas as atualizacoes realizadas no cadastro do usuario logado
    [HttpGet]
    public async Task<IActionResult> RelatorioAtualizacoes()
    {
        var userId = User.GetUserId();
        var usuario = await _context.Usuarios
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.IdUsuario == userId);

        if (usuario is null)
            return NotFound();

        var relatorio = await MontarRelatorioAtualizacoesAsync(usuario);
        return View(relatorio);
    }

    [HttpGet]
    public async Task<IActionResult> ExportarRelatorioAtualizacoesJson()
    {
        var userId = User.GetUserId();
        var usuario = await _context.Usuarios
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.IdUsuario == userId);

        if (usuario is null)
            return NotFound();

        var relatorio = await MontarRelatorioAtualizacoesAsync(usuario);
        var payload = new
        {
            base_legal = "LGPD — Art. 14 e Art. 18 (Direito de acesso e transparência sobre atualizações nos dados pessoais do titular)",
            data_geracao_utc = relatorio.DataGeracaoUtc,
            titular = new
            {
                relatorio.IdUsuario,
                relatorio.Nome,
                relatorio.Email,
                Perfil = relatorio.PerfilNome,
                relatorio.Ativo,
                relatorio.DataCadastro
            },
            total_atualizacoes = relatorio.Atualizacoes.Count,
            atualizacoes = relatorio.Atualizacoes.Select(a => new
            {
                a.IdHistorico,
                a.DataAlteracao,
                TipoAcao = a.TipoAcao.ToString(),
                a.TabelaAlterada,
                a.ResponsavelNome,
                a.ResponsavelEmail,
                a.Descricao
            })
        };

        var json = JsonSerializer.Serialize(
            payload,
            new JsonSerializerOptions { WriteIndented = true });

        var bytes = Encoding.UTF8.GetBytes(json);
        return File(bytes, "application/json", $"relatorio-atualizacoes-lgpd-{usuario.IdUsuario}.json");
    }

    [HttpGet]
    public async Task<IActionResult> ExportarRelatorioAtualizacoesCsv()
    {
        var userId = User.GetUserId();
        var usuario = await _context.Usuarios
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.IdUsuario == userId);

        if (usuario is null)
            return NotFound();

        var relatorio = await MontarRelatorioAtualizacoesAsync(usuario);
        var sb = new StringBuilder();
        sb.AppendLine("IdHistorico;DataAlteracaoUtc;TipoAcao;Tabela;Responsavel;EmailResponsavel;Descricao");

        foreach (var item in relatorio.Atualizacoes)
        {
            sb.AppendLine(string.Join(";",
                item.IdHistorico,
                item.DataAlteracao.ToString("yyyy-MM-dd HH:mm:ss"),
                item.TipoAcao,
                EscaparCsv(item.TabelaAlterada),
                EscaparCsv(item.ResponsavelNome),
                EscaparCsv(item.ResponsavelEmail),
                EscaparCsv(item.Descricao)));
        }

        var bom = Encoding.UTF8.GetPreamble();
        var csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
        var bytes = bom.Concat(csvBytes).ToArray();

        return File(bytes, "text/csv; charset=utf-8", $"relatorio-atualizacoes-lgpd-{usuario.IdUsuario}.csv");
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

        var atualizacoesConta = await ObterAtualizacoesUsuarioAsync(usuario);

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
            atualizacoes_conta = atualizacoesConta.Select(a => new
            {
                a.IdHistorico,
                a.DataAlteracao,
                TipoAcao = a.TipoAcao.ToString(),
                a.ResponsavelNome,
                a.Descricao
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

        var json = JsonSerializer.Serialize(
            payload,
            new JsonSerializerOptions { WriteIndented = true });

        var bytes = Encoding.UTF8.GetBytes(json);
        return File(bytes, "application/json", $"meus-dados-lgpd-{usuario.IdUsuario}.json");
    }

    private async Task<RelatorioAtualizacoesUsuarioDto> MontarRelatorioAtualizacoesAsync(Usuario usuario)
    {
        var atualizacoes = await ObterAtualizacoesUsuarioAsync(usuario);

        return new RelatorioAtualizacoesUsuarioDto
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
            PerfilNome = usuario.Perfil.Nome,
            Ativo = usuario.Ativo,
            DataCadastro = usuario.DataCadastro,
            DataGeracaoUtc = DateTime.UtcNow,
            Atualizacoes = atualizacoes
        };
    }

    private async Task<List<ItemAtualizacaoUsuarioDto>> ObterAtualizacoesUsuarioAsync(Usuario usuario)
    {
        var idMarcador = $"#{usuario.IdUsuario} ";
        var emailMarcador = $"({usuario.Email})";

        return await _context.HistoricoAlteracoes
            .Include(h => h.Usuario)
            .Where(h => h.TabelaAlterada == "usuarios" &&
                (h.IdUsuario == usuario.IdUsuario ||
                 h.Descricao.Contains(idMarcador) ||
                 h.Descricao.Contains(emailMarcador)))
            .OrderByDescending(h => h.DataAlteracao)
            .Select(h => new ItemAtualizacaoUsuarioDto
            {
                IdHistorico = h.IdHistorico,
                DataAlteracao = h.DataAlteracao,
                TipoAcao = h.TipoAcao,
                TabelaAlterada = h.TabelaAlterada,
                ResponsavelNome = h.Usuario != null ? h.Usuario.Nome : "Sistema",
                ResponsavelEmail = h.Usuario != null ? h.Usuario.Email : string.Empty,
                Descricao = h.Descricao
            })
            .ToListAsync();
    }

    private static string EscaparCsv(string valor)
    {
        var texto = valor.Replace("\"", "\"\"");
        return $"\"{texto}\"";
    }
}
