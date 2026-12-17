using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Modules.Lgpd.Dto;

public class RelatorioAtualizacoesUsuarioDto
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PerfilNome { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public DateTime DataCadastro { get; set; }
    public DateTime DataGeracaoUtc { get; set; }
    public List<ItemAtualizacaoUsuarioDto> Atualizacoes { get; set; } = new();
}

public class ItemAtualizacaoUsuarioDto
{
    public int IdHistorico { get; set; }
    public DateTime DataAlteracao { get; set; }
    public TipoAcaoAuditoria TipoAcao { get; set; }
    public string TabelaAlterada { get; set; } = string.Empty;
    public string ResponsavelNome { get; set; } = string.Empty;
    public string ResponsavelEmail { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}
