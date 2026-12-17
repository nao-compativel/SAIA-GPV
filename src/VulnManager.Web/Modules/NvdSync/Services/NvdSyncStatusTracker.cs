namespace VulnManager.Web.Modules.NvdSync.Services;

public sealed class NvdSyncStatusTracker
{
    private readonly object _lock = new();
    private int _itensNaFila;
    private bool _emExecucao;
    private DateTime? _ultimaExecucaoUtc;
    private string? _ultimoResumo;
    private string? _ultimoErro;

    public void IncrementarFila()
    {
        lock (_lock) _itensNaFila++;
    }

    public void DecrementarFila()
    {
        lock (_lock)
        {
            if (_itensNaFila > 0) _itensNaFila--;
        }
    }

    public void IniciarExecucao()
    {
        lock (_lock)
        {
            _emExecucao = true;
            _ultimoErro = null;
        }
    }

    public void FinalizarSucesso(string resumo)
    {
        lock (_lock)
        {
            _emExecucao = false;
            _ultimaExecucaoUtc = DateTime.UtcNow;
            _ultimoResumo = resumo;
            _ultimoErro = null;
        }
    }

    public void FinalizarErro(string erro)
    {
        lock (_lock)
        {
            _emExecucao = false;
            _ultimaExecucaoUtc = DateTime.UtcNow;
            _ultimoErro = erro;
        }
    }

    public NvdSyncStatusSnapshot ObterSnapshot()
    {
        lock (_lock)
        {
            return new NvdSyncStatusSnapshot(
                _emExecucao,
                _itensNaFila,
                _ultimaExecucaoUtc,
                _ultimoResumo,
                _ultimoErro);
        }
    }
}

public sealed record NvdSyncStatusSnapshot(
    bool EmExecucao,
    int ItensNaFila,
    DateTime? UltimaExecucaoUtc,
    string? UltimoResumo,
    string? UltimoErro);
