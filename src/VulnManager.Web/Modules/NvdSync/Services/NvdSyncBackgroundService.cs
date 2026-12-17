using VulnManager.Web.Modules.NvdSync.Queues;

namespace VulnManager.Web.Modules.NvdSync.Services;

/// <summary>
/// Serviço em segundo plano (HostedService) que consome a fila de sincronização NVD/CWE.
/// </summary>
public sealed class NvdSyncBackgroundService : BackgroundService
{
    private readonly NvdSyncQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly NvdSyncStatusTracker _statusTracker;
    private readonly ILogger<NvdSyncBackgroundService> _logger;

    public NvdSyncBackgroundService(
        NvdSyncQueue queue,
        IServiceScopeFactory scopeFactory,
        NvdSyncStatusTracker statusTracker,
        ILogger<NvdSyncBackgroundService> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _statusTracker = statusTracker;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NvdSyncBackgroundService iniciado.");

        await foreach (var request in _queue.DequeueAllAsync(stoppingToken))
        {
            _statusTracker.IniciarExecucao();
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var syncService = scope.ServiceProvider.GetRequiredService<NvdSyncService>();
                var resumo = await syncService.SincronizarAsync(request, stoppingToken);
                _statusTracker.FinalizarSucesso(resumo);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro durante execução em segundo plano do NvdSync.");
                _statusTracker.FinalizarErro($"Falha na sincronização: {ex.Message}");
            }
        }
    }
}
