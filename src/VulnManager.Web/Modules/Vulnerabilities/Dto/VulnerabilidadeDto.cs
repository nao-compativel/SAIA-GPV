using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Modules.Vulnerabilities.Dto;

/// <summary>
/// DTO base preparado na Semana 01/02 para o mapeamento dos campos da NVD API v2.0 e CWE-CAPEC.
/// </summary>
public class VulnerabilidadeDto
{
    public string Cve { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal? Cvss { get; set; }
    public SeveridadeVulnerabilidade Severidade { get; set; } = SeveridadeVulnerabilidade.DESCONHECIDA;
    public string? Cwe { get; set; }
    public DateOnly? DataPublicacao { get; set; }
    public DateOnly? DataModificacao { get; set; }
    public string? Cpe { get; set; }
    public string? Fonte { get; set; }
}
