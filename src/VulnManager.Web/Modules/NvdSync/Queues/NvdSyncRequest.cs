namespace VulnManager.Web.Modules.NvdSync.Queues;

public sealed class NvdSyncRequest
{
    public string? CveId { get; init; }
    public string? KeywordSearch { get; init; }
    public int ResultsPerPage { get; init; } = 20;
    public int? RequestedByUserId { get; init; }
    public DateTime RequestedAtUtc { get; init; } = DateTime.UtcNow;
}
