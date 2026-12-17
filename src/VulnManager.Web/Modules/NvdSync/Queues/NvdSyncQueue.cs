using System.Runtime.CompilerServices;
using System.Threading.Channels;
using VulnManager.Web.Modules.NvdSync.Services;

namespace VulnManager.Web.Modules.NvdSync.Queues;

public sealed class NvdSyncQueue : INvdSyncQueue
{
    private readonly Channel<NvdSyncRequest> _channel = Channel.CreateUnbounded<NvdSyncRequest>();
    private readonly NvdSyncStatusTracker _statusTracker;

    public NvdSyncQueue(NvdSyncStatusTracker statusTracker)
    {
        _statusTracker = statusTracker;
    }

    public Task EnqueueSyncAsync(string? cveId = null, CancellationToken cancellationToken = default)
    {
        return EnqueueSyncAsync(new NvdSyncRequest { CveId = cveId }, cancellationToken);
    }

    public async Task EnqueueSyncAsync(NvdSyncRequest request, CancellationToken cancellationToken = default)
    {
        await _channel.Writer.WriteAsync(request, cancellationToken);
        _statusTracker.IncrementarFila();
    }

    public async IAsyncEnumerable<NvdSyncRequest> DequeueAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var item in _channel.Reader.ReadAllAsync(cancellationToken))
        {
            _statusTracker.DecrementarFila();
            yield return item;
        }
    }
}
