using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Services;

// Centraliza a gravacao dos logs na tabela 'historico_alteracoes' toda vez que alguem muda algo no sistema
public class AuditLogService
{
    private readonly AppDbContext _context;

    public AuditLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegistrarAsync(
        int idUsuario,
        string tabelaAlterada,
        TipoAcaoAuditoria tipoAcao,
        string descricao)
    {
        var registro = new HistoricoAlteracao
        {
            IdUsuario = idUsuario,
            TabelaAlterada = tabelaAlterada,
            TipoAcao = tipoAcao,
            Descricao = descricao,
            DataAlteracao = DateTime.UtcNow
        };

        _context.HistoricoAlteracoes.Add(registro);
        await _context.SaveChangesAsync();
    }
}
