namespace VulnManager.Web.Config;

public class ExternalApisOptions
{
    public const string SectionName = "ExternalApis";

    public string NvdBaseUrl { get; set; } = "https://services.nvd.nist.gov/rest/json/cves/2.0";
    public string NvdApiKey { get; set; } = string.Empty;
    public string CweCapecBaseUrl { get; set; } = "https://cwe-api.mitre.org/api/v1";
}
