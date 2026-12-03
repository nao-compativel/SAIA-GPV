namespace VulnManager.Web.Modules.NvdSync.Queues;

/// <summary>
/// Estrutura base preparada na Semana 01 para o módulo de sincronização assíncrona com a NVD API v2.0.
/// Será implementada nas próximas semanas da Etapa 1.
/// </summary>
public interface INvdSyncQueue
{
    Task EnqueueSyncAsync(string? cveId = null, CancellationToken cancellationToken = default);
}
