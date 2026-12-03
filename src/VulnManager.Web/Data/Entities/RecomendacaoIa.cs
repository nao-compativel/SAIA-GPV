using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum NivelUrgenciaIa
{
    BAIXA,
    MEDIA,
    ALTA,
    IMEDIATA
}

[Table("recomendacoes_ia")]
public class RecomendacaoIa
{
    [Key]
    [Column("id_recomendacao")]
    public int IdRecomendacao { get; set; }

    [Column("id_registro")]
    public int IdRegistro { get; set; }

    [Required]
    [Column("recomendacao")]
    public string Recomendacao { get; set; } = string.Empty;

    [Column("justificativa")]
    public string? Justificativa { get; set; }

    [Column("nivel_urgencia")]
    public NivelUrgenciaIa NivelUrgencia { get; set; } = NivelUrgenciaIa.MEDIA;

    [Column("data_geracao")]
    public DateTime DataGeracao { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(IdRegistro))]
    public AtivoVulnerabilidade AtivoVulnerabilidade { get; set; } = null!;
}
