using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum TipoAcaoAuditoria
{
    INSERT,
    UPDATE,
    DELETE
}

[Table("historico_alteracoes")]
public class HistoricoAlteracao
{
    [Key]
    [Column("id_historico")]
    public int IdHistorico { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("tabela_alterada")]
    public string TabelaAlterada { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("tipo_acao")]
    public TipoAcaoAuditoria TipoAcao { get; set; }

    [Required]
    [Column("descricao")]
    public string Descricao { get; set; } = string.Empty;

    [Column("data_alteracao")]
    public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;
}
