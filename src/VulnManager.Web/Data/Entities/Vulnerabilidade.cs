using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

// Severidade igual aos valores que vem no campo cvssData.baseSeverity do JSON da NVD v2.0
public enum CvssBaseSeverity
{
    NONE,
    LOW,
    MEDIUM,
    HIGH,
    CRITICAL
}

// Tabela espelhada no objeto vulnerabilities[].cve da API NVD v2.0 + enriquecimento da CWE-CAPEC REST API
[Table("vulnerabilidades")]
public class Vulnerabilidade
{
    [Key]
    [Column("id_vulnerabilidade")]
    public int IdVulnerabilidade { get; set; }

    // cve.id (ex: CVE-2017-11882)
    [Required]
    [MaxLength(30)]
    [Column("cve_id")]
    public string CveId { get; set; } = string.Empty;

    // cve.sourceIdentifier (ex: secure@microsoft.com ou nvd@nist.gov)
    [MaxLength(100)]
    [Column("source_identifier")]
    public string? SourceIdentifier { get; set; }

    // cve.vulnStatus (ex: Analyzed, Modified, Awaiting Analysis, Rejected)
    [MaxLength(40)]
    [Column("vuln_status")]
    public string? VulnStatus { get; set; }

    // cve.published (ISO-8601 completo com data e hora)
    [Column("published")]
    public DateTime? Published { get; set; }

    // cve.lastModified (usado pra sincronizacao incremental com a NVD)
    [Column("last_modified")]
    public DateTime? LastModified { get; set; }

    // cve.descriptions[].value
    [Column("description")]
    public string? Description { get; set; }

    // cve.descriptions[].lang (ex: en, pt)
    [MaxLength(10)]
    [Column("description_lang")]
    public string? DescriptionLang { get; set; }

    // metrics.cvssMetricV31[0].cvssData.version (ex: 3.1, 3.0, 2.0)
    [MaxLength(10)]
    [Column("cvss_version")]
    public string? CvssVersion { get; set; }

    // metrics.cvssMetricV31[0].cvssData.vectorString
    [MaxLength(120)]
    [Column("cvss_vector_string")]
    public string? CvssVectorString { get; set; }

    // metrics.cvssMetricV31[0].cvssData.baseScore
    [Column("cvss_base_score", TypeName = "decimal(3,1)")]
    public decimal? CvssBaseScore { get; set; }

    // metrics.cvssMetricV31[0].cvssData.baseSeverity
    [Column("cvss_base_severity")]
    public CvssBaseSeverity CvssBaseSeverity { get; set; } = CvssBaseSeverity.NONE;

    // metrics.cvssMetricV31[0].exploitabilityScore
    [Column("exploitability_score", TypeName = "decimal(3,1)")]
    public decimal? ExploitabilityScore { get; set; }

    // metrics.cvssMetricV31[0].impactScore
    [Column("impact_score", TypeName = "decimal(3,1)")]
    public decimal? ImpactScore { get; set; }

    // weaknesses[0].description[0].value (ex: CWE-787)
    [MaxLength(30)]
    [Column("cwe_id")]
    public string? CweId { get; set; }

    // Enriquecido pela API CWE-CAPEC (/api/v1/cwe/weakness/{id} -> Name)
    [MaxLength(200)]
    [Column("cwe_name")]
    public string? CweName { get; set; }

    // Enriquecido pela API CWE-CAPEC (/api/v1/cwe/weakness/{id} -> Description)
    [Column("cwe_description")]
    public string? CweDescription { get; set; }

    // Primeiro criteria CPE principal encontrado em configurations[].nodes[].cpeMatch[]
    [MaxLength(255)]
    [Column("cpe_criteria")]
    public string? CpeCriteria { get; set; }

    // cve.references[] salvo em JSON pra consulta de links de patch/advisory sem precisar criar outra tabela
    [Column("references_json")]
    public string? ReferencesJson { get; set; }

    // Controle interno de quando o sistema puxou esse registro da NVD
    [Column("data_sincronizacao")]
    public DateTime DataSincronizacao { get; set; } = DateTime.UtcNow;

    public ICollection<VersaoAfetada> VersoesAfetadas { get; set; } = new List<VersaoAfetada>();
    public ICollection<AtivoVulnerabilidade> AtivoVulnerabilidades { get; set; } = new List<AtivoVulnerabilidade>();
}
