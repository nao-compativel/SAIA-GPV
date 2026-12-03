using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum SeveridadeVulnerabilidade
{
    DESCONHECIDA,
    BAIXA,
    MEDIA,
    ALTA,
    CRITICA
}

[Table("vulnerabilidades")]
public class Vulnerabilidade
{
    [Key]
    [Column("id_vulnerabilidade")]
    public int IdVulnerabilidade { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("cve")]
    public string Cve { get; set; } = string.Empty;

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("cvss", TypeName = "decimal(3,1)")]
    public decimal? Cvss { get; set; }

    [Column("severidade")]
    public SeveridadeVulnerabilidade Severidade { get; set; } = SeveridadeVulnerabilidade.DESCONHECIDA;

    [MaxLength(30)]
    [Column("cwe")]
    public string? Cwe { get; set; }

    [Column("data_publicacao")]
    public DateOnly? DataPublicacao { get; set; }

    [Column("data_modificacao")]
    public DateOnly? DataModificacao { get; set; }

    [MaxLength(255)]
    [Column("cpe")]
    public string? Cpe { get; set; }

    [MaxLength(100)]
    [Column("fonte")]
    public string? Fonte { get; set; }

    [Column("data_sincronizacao")]
    public DateTime DataSincronizacao { get; set; } = DateTime.UtcNow;

    public ICollection<VersaoAfetada> VersoesAfetadas { get; set; } = new List<VersaoAfetada>();
    public ICollection<AtivoVulnerabilidade> AtivoVulnerabilidades { get; set; } = new List<AtivoVulnerabilidade>();
}
