using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum NivelRisco
{
    BAIXO,
    MEDIO,
    ALTO,
    CRITICO
}

[Table("priorizacoes")]
public class Priorizacao
{
    [Key]
    [Column("id_priorizacao")]
    public int IdPriorizacao { get; set; }

    [Column("id_registro")]
    public int IdRegistro { get; set; }

    [Column("id_analista")]
    public int IdAnalista { get; set; }

    [Column("pontuacao_risco", TypeName = "decimal(5,2)")]
    public decimal PontuacaoRisco { get; set; }

    [Column("nivel_risco")]
    public NivelRisco NivelRisco { get; set; } = NivelRisco.MEDIO;

    [Column("justificativa")]
    public string? Justificativa { get; set; }

    [Column("data_priorizacao")]
    public DateTime DataPriorizacao { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(IdRegistro))]
    public AtivoVulnerabilidade AtivoVulnerabilidade { get; set; } = null!;

    [ForeignKey(nameof(IdAnalista))]
    public Usuario Analista { get; set; } = null!;
}
