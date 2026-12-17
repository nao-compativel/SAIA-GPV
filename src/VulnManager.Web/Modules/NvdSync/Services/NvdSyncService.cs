using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Modules.NvdSync.Queues;
using VulnManager.Web.Services;

namespace VulnManager.Web.Modules.NvdSync.Services;

public class NvdSyncService
{
    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ExternalApisOptions _apiOptions;
    private readonly AuditLogService _auditLog;
    private readonly ILogger<NvdSyncService> _logger;

    public NvdSyncService(
        AppDbContext context,
        IHttpClientFactory httpClientFactory,
        IOptions<ExternalApisOptions> apiOptions,
        AuditLogService auditLog,
        ILogger<NvdSyncService> logger)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _apiOptions = apiOptions.Value;
        _auditLog = auditLog;
        _logger = logger;
    }

    public async Task<string> SincronizarAsync(NvdSyncRequest request, CancellationToken cancellationToken = default)
    {
        var url = MontarUrlNvd(request);
        _logger.LogInformation("Iniciando sincronização NVD: {Url}", url);

        using var client = _httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(45);

        using var jsonDoc = await ObterJsonComRetryAsync(client, url, incluirNvdApiKey: true, cancellationToken);
        if (!jsonDoc.RootElement.TryGetProperty("vulnerabilities", out var vulnerabilitiesEl) ||
            vulnerabilitiesEl.ValueKind != JsonValueKind.Array)
        {
            return "Nenhuma vulnerabilidade retornada pela NVD.";
        }

        var cweCache = new Dictionary<string, (string? Name, string? Description)>(StringComparer.OrdinalIgnoreCase);
        var inseridas = 0;
        var atualizadas = 0;
        var versoesSalvas = 0;

        foreach (var item in vulnerabilitiesEl.EnumerateArray())
        {
            if (!item.TryGetProperty("cve", out var cveEl))
                continue;

            var cveId = ObterString(cveEl, "id");
            if (string.IsNullOrWhiteSpace(cveId))
                continue;

            var existente = await _context.Vulnerabilidades
                .Include(v => v.VersoesAfetadas)
                .FirstOrDefaultAsync(v => v.CveId == cveId, cancellationToken);

            var vuln = existente ?? new Vulnerabilidade { CveId = Truncar(cveId, 30)! };

            vuln.SourceIdentifier = Truncar(ObterString(cveEl, "sourceIdentifier"), 100);
            vuln.VulnStatus = Truncar(ObterString(cveEl, "vulnStatus"), 40);
            vuln.Published = ObterDataUtc(cveEl, "published");
            vuln.LastModified = ObterDataUtc(cveEl, "lastModified");

            var (desc, lang) = ExtrairDescricao(cveEl);
            vuln.Description = desc;
            vuln.DescriptionLang = Truncar(lang, 10);

            ExtrairCvss(cveEl, vuln);

            var cweId = ExtrairCweId(cveEl);
            vuln.CweId = Truncar(cweId, 30);

            if (!string.IsNullOrWhiteSpace(cweId))
            {
                var (cweName, cweDesc) = await ConsultarCweComCacheAsync(client, cweId, cweCache, cancellationToken);
                vuln.CweName = Truncar(cweName, 200);
                vuln.CweDescription = cweDesc;
            }

            if (cveEl.TryGetProperty("references", out var refsEl) && refsEl.ValueKind == JsonValueKind.Array)
                vuln.ReferencesJson = refsEl.GetRawText();

            var versoes = ExtrairVersoesAfetadas(cveEl);
            vuln.CpeCriteria = Truncar(
                versoes.FirstOrDefault(v => v.Vulnerable)?.Criteria ?? versoes.FirstOrDefault()?.Criteria,
                255);
            vuln.DataSincronizacao = DateTime.UtcNow;

            if (existente is null)
            {
                foreach (var v in versoes)
                    vuln.VersoesAfetadas.Add(v);

                _context.Vulnerabilidades.Add(vuln);
                inseridas++;
            }
            else
            {
                _context.VersoesAfetadas.RemoveRange(existente.VersoesAfetadas);
                foreach (var v in versoes)
                    existente.VersoesAfetadas.Add(v);

                atualizadas++;
            }

            versoesSalvas += versoes.Count;
        }

        await _context.SaveChangesAsync(cancellationToken);

        var resumo = $"Sincronização NVD/CWE concluída: {inseridas} inserida(s), {atualizadas} atualizada(s), {versoesSalvas} versão(ões) afetada(s).";
        _logger.LogInformation("{Resumo}", resumo);

        if (request.RequestedByUserId.HasValue && (inseridas > 0 || atualizadas > 0))
        {
            await _auditLog.RegistrarAsync(
                request.RequestedByUserId.Value,
                "vulnerabilidades",
                inseridas > 0 ? TipoAcaoAuditoria.INSERT : TipoAcaoAuditoria.UPDATE,
                resumo);
        }

        return resumo;
    }

    private string MontarUrlNvd(NvdSyncRequest request)
    {
        var baseUrl = _apiOptions.NvdBaseUrl.TrimEnd('/');
        var limit = Math.Clamp(request.ResultsPerPage, 1, 200);

        if (!string.IsNullOrWhiteSpace(request.CveId))
            return $"{baseUrl}?cveId={Uri.EscapeDataString(request.CveId.Trim().ToUpperInvariant())}";

        if (!string.IsNullOrWhiteSpace(request.KeywordSearch))
            return $"{baseUrl}?keywordSearch={Uri.EscapeDataString(request.KeywordSearch.Trim())}&resultsPerPage={limit}";

        var end = DateTime.UtcNow;
        var start = end.AddDays(-7);
        return $"{baseUrl}?lastModStartDate={start:yyyy-MM-ddTHH:mm:ss.fff}&lastModEndDate={end:yyyy-MM-ddTHH:mm:ss.fff}&resultsPerPage={limit}";
    }

    private async Task<JsonDocument> ObterJsonComRetryAsync(
        HttpClient client,
        string url,
        bool incluirNvdApiKey,
        CancellationToken cancellationToken)
    {
        const int maxTentativas = 3;
        for (var tentativa = 1; ; tentativa++)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.TryAddWithoutValidation("User-Agent", "VulnManager-TCC/1.0");
            if (incluirNvdApiKey && !string.IsNullOrWhiteSpace(_apiOptions.NvdApiKey))
                req.Headers.TryAddWithoutValidation("apiKey", _apiOptions.NvdApiKey);

            using var resp = await client.SendAsync(req, cancellationToken);
            if ((resp.StatusCode == HttpStatusCode.TooManyRequests || resp.StatusCode == HttpStatusCode.Forbidden) &&
                tentativa < maxTentativas)
            {
                var delay = TimeSpan.FromSeconds(Math.Pow(2, tentativa));
                _logger.LogWarning("Rate limit ({StatusCode}) ao consultar {Url}. Aguardando {Delay}s...", resp.StatusCode, url, delay.TotalSeconds);
                await Task.Delay(delay, cancellationToken);
                continue;
            }

            resp.EnsureSuccessStatusCode();
            await using var stream = await resp.Content.ReadAsStreamAsync(cancellationToken);
            return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        }
    }

    private async Task<(string? Name, string? Description)> ConsultarCweComCacheAsync(
        HttpClient client,
        string cweId,
        Dictionary<string, (string? Name, string? Description)> cache,
        CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(cweId, out var cached))
            return cached;

        var numericId = new string(cweId.Where(char.IsDigit).ToArray());
        if (string.IsNullOrWhiteSpace(numericId))
            return (null, null);

        try
        {
            var url = $"{_apiOptions.CweCapecBaseUrl.TrimEnd('/')}/cwe/weakness/{numericId}";
            using var doc = await ObterJsonComRetryAsync(client, url, incluirNvdApiKey: false, cancellationToken);

            if (doc.RootElement.TryGetProperty("Weaknesses", out var weaknesses) &&
                weaknesses.ValueKind == JsonValueKind.Array &&
                weaknesses.GetArrayLength() > 0)
            {
                var first = weaknesses[0];
                var result = (ObterString(first, "Name"), ObterString(first, "Description"));
                cache[cweId] = result;
                return result;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Não foi possível enriquecer {CweId} via CWE-CAPEC REST API.", cweId);
        }

        cache[cweId] = (null, null);
        return (null, null);
    }

    private static (string? Description, string? Lang) ExtrairDescricao(JsonElement cveEl)
    {
        if (!cveEl.TryGetProperty("descriptions", out var descs) || descs.ValueKind != JsonValueKind.Array)
            return (null, null);

        string? fallbackValue = null;
        string? fallbackLang = null;

        foreach (var item in descs.EnumerateArray())
        {
            var lang = ObterString(item, "lang");
            var val = ObterString(item, "value");
            if (string.Equals(lang, "pt", StringComparison.OrdinalIgnoreCase))
                return (val, lang);

            if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) && fallbackValue is null)
            {
                fallbackValue = val;
                fallbackLang = lang;
            }
            else if (fallbackValue is null)
            {
                fallbackValue = val;
                fallbackLang = lang;
            }
        }

        return (fallbackValue, fallbackLang);
    }

    private static void ExtrairCvss(JsonElement cveEl, Vulnerabilidade vuln)
    {
        if (!cveEl.TryGetProperty("metrics", out var metricsEl) || metricsEl.ValueKind != JsonValueKind.Object)
            return;

        foreach (var propName in new[] { "cvssMetricV31", "cvssMetricV30", "cvssMetricV2" })
        {
            if (!metricsEl.TryGetProperty(propName, out var arr) ||
                arr.ValueKind != JsonValueKind.Array ||
                arr.GetArrayLength() == 0)
                continue;

            var metric = arr[0];
            vuln.ExploitabilityScore = ObterDecimal(metric, "exploitabilityScore");
            vuln.ImpactScore = ObterDecimal(metric, "impactScore");

            if (metric.TryGetProperty("cvssData", out var data))
            {
                vuln.CvssVersion = Truncar(ObterString(data, "version"), 10);
                vuln.CvssVectorString = Truncar(ObterString(data, "vectorString"), 120);
                vuln.CvssBaseScore = ObterDecimal(data, "baseScore");

                var sevStr = ObterString(data, "baseSeverity") ?? ObterString(metric, "baseSeverity");
                if (Enum.TryParse<CvssBaseSeverity>(sevStr, true, out var parsedSev))
                    vuln.CvssBaseSeverity = parsedSev;
            }

            return;
        }
    }

    private static string? ExtrairCweId(JsonElement cveEl)
    {
        if (!cveEl.TryGetProperty("weaknesses", out var weaknesses) || weaknesses.ValueKind != JsonValueKind.Array)
            return null;

        foreach (var w in weaknesses.EnumerateArray())
        {
            if (!w.TryGetProperty("description", out var descs) || descs.ValueKind != JsonValueKind.Array)
                continue;

            foreach (var d in descs.EnumerateArray())
            {
                var val = ObterString(d, "value");
                if (!string.IsNullOrWhiteSpace(val) && val.StartsWith("CWE-", StringComparison.OrdinalIgnoreCase))
                    return val;
            }
        }

        return null;
    }

    private static List<VersaoAfetada> ExtrairVersoesAfetadas(JsonElement cveEl)
    {
        var lista = new List<VersaoAfetada>();
        if (!cveEl.TryGetProperty("configurations", out var configs) || configs.ValueKind != JsonValueKind.Array)
            return lista;

        foreach (var cfg in configs.EnumerateArray())
        {
            if (!cfg.TryGetProperty("nodes", out var nodes) || nodes.ValueKind != JsonValueKind.Array)
                continue;

            foreach (var node in nodes.EnumerateArray())
            {
                if (!node.TryGetProperty("cpeMatch", out var matches) || matches.ValueKind != JsonValueKind.Array)
                    continue;

                foreach (var m in matches.EnumerateArray())
                {
                    var criteria = ObterString(m, "criteria");
                    if (string.IsNullOrWhiteSpace(criteria))
                        continue;

                    var partes = criteria.Split(':');
                    lista.Add(new VersaoAfetada
                    {
                        MatchCriteriaId = Truncar(ObterString(m, "matchCriteriaId"), 64),
                        Criteria = Truncar(criteria, 255)!,
                        Vulnerable = m.TryGetProperty("vulnerable", out var vEl) && vEl.ValueKind == JsonValueKind.True,
                        CpePart = partes.Length > 2 ? Truncar(partes[2], 10) : null,
                        Vendor = partes.Length > 3 ? Truncar(partes[3], 100) : null,
                        Product = partes.Length > 4 ? Truncar(partes[4], 150) : null,
                        Version = partes.Length > 5 ? Truncar(partes[5], 100) : null,
                        VersionStartIncluding = Truncar(ObterString(m, "versionStartIncluding"), 100),
                        VersionStartExcluding = Truncar(ObterString(m, "versionStartExcluding"), 100),
                        VersionEndIncluding = Truncar(ObterString(m, "versionEndIncluding"), 100),
                        VersionEndExcluding = Truncar(ObterString(m, "versionEndExcluding"), 100)
                    });
                }
            }
        }

        return lista;
    }

    private static string? ObterString(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String
            ? val.GetString()
            : null;

    private static decimal? ObterDecimal(JsonElement el, string prop)
    {
        if (!el.TryGetProperty(prop, out var val) || val.ValueKind != JsonValueKind.Number)
            return null;

        return val.TryGetDecimal(out var dec) ? dec : null;
    }

    private static DateTime? ObterDataUtc(JsonElement el, string prop)
    {
        var raw = ObterString(el, prop);
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        return DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var dt)
            ? dt
            : null;
    }

    private static string? Truncar(string? valor, int max) =>
        valor is null ? null : (valor.Length <= max ? valor : valor[..max]);
}
