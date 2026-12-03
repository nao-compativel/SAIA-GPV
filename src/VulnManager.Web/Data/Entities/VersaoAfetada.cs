using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

// Espelha cada item de configurations[].nodes[].cpeMatch[] do JSON da NVD v2.0 + parse do CPE 2.3
[Table("versoes_afetadas")]
public class VersaoAfetada
{
    [Key]
    [Column("id_versao")]
    public int IdVersao { get; set; }

    [Column("id_vulnerabilidade")]
    public int IdVulnerabilidade { get; set; }

    // cpeMatch.matchCriteriaId (UUID unico do criterio na NVD)
    [MaxLength(64)]
    [Column("match_criteria_id")]
    public string? MatchCriteriaId { get; set; }

    // cpeMatch.criteria (string CPE 2.3 completa)
    [Required]
    [MaxLength(255)]
    [Column("criteria")]
    public string Criteria { get; set; } = string.Empty;

    // cpeMatch.vulnerable (true/false direto do JSON)
    [Column("vulnerable")]
    public bool Vulnerable { get; set; } = true;

    // Segmentos extraidos da string CPE 2.3 (cpe:2.3:<part>:<vendor>:<product>:<version>:...)
    [MaxLength(10)]
    [Column("cpe_part")]
    public string? CpePart { get; set; }

    [MaxLength(100)]
    [Column("vendor")]
    public string? Vendor { get; set; }

    [MaxLength(150)]
    [Column("product")]
    public string? Product { get; set; }

    [MaxLength(100)]
    [Column("version")]
    public string? Version { get; set; }

    // Faixas exatas de versao que vem no JSON da NVD (inclusive e exclusive separados pra nao perder precisao)
    [MaxLength(100)]
    [Column("version_start_including")]
    public string? VersionStartIncluding { get; set; }

    [MaxLength(100)]
    [Column("version_start_excluding")]
    public string? VersionStartExcluding { get; set; }

    [MaxLength(100)]
    [Column("version_end_including")]
    public string? VersionEndIncluding { get; set; }

    [MaxLength(100)]
    [Column("version_end_excluding")]
    public string? VersionEndExcluding { get; set; }

    [ForeignKey(nameof(IdVulnerabilidade))]
    public Vulnerabilidade Vulnerabilidade { get; set; } = null!;
}
