namespace VulnManager.Web.Modules.NvdSync.Queues;

/// <summary>
/// Fila assíncrona para solicitações de sincronização com a NVD API v2.0 e CWE-CAPEC REST API.
/// </summary>
public interface INvdSyncQueue
{
    Task EnqueueSyncAsync(string? cveId = null, CancellationToken cancellationToken = default);
    Task EnqueueSyncAsync(NvdSyncRequest request, CancellationToken cancellationToken = default);
}
