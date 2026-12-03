using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Modules.Vulnerabilities.Dto;

// DTO alinhado diretamente aos campos do JSON da NVD API v2.0 + CWE-CAPEC REST API
public class VulnerabilidadeDto
{
    public string CveId { get; set; } = string.Empty;
    public string? SourceIdentifier { get; set; }
    public string? VulnStatus { get; set; }
    public DateTime? Published { get; set; }
    public DateTime? LastModified { get; set; }
    public string? Description { get; set; }
    public string? DescriptionLang { get; set; }

    public string? CvssVersion { get; set; }
    public string? CvssVectorString { get; set; }
    public decimal? CvssBaseScore { get; set; }
    public CvssBaseSeverity CvssBaseSeverity { get; set; } = CvssBaseSeverity.NONE;
    public decimal? ExploitabilityScore { get; set; }
    public decimal? ImpactScore { get; set; }

    public string? CweId { get; set; }
    public string? CweName { get; set; }
    public string? CweDescription { get; set; }

    public string? CpeCriteria { get; set; }
    public string? ReferencesJson { get; set; }
}
