using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum StatusTratamento
{
    PENDENTE,
    EM_ANDAMENTO,
    CONCLUIDO,
    CANCELADO
}

[Table("tratamentos")]
public class Tratamento
{
    [Key]
    [Column("id_tratamento")]
    public int IdTratamento { get; set; }

    [Column("id_registro")]
    public int IdRegistro { get; set; }

    [Column("id_analista")]
    public int IdAnalista { get; set; }

    [Required]
    [Column("acao_realizada")]
    public string AcaoRealizada { get; set; } = string.Empty;

    [Column("status")]
    public StatusTratamento Status { get; set; } = StatusTratamento.PENDENTE;

    [Column("data_inicio")]
    public DateTime DataInicio { get; set; } = DateTime.UtcNow;

    [Column("data_conclusao")]
    public DateTime? DataConclusao { get; set; }

    [Column("observacoes")]
    public string? Observacoes { get; set; }

    [ForeignKey(nameof(IdRegistro))]
    public AtivoVulnerabilidade AtivoVulnerabilidade { get; set; } = null!;

    [ForeignKey(nameof(IdAnalista))]
    public Usuario Analista { get; set; } = null!;
}
