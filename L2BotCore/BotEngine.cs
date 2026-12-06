namespace L2BotCore;

public sealed class BotEngine : IDisposable
{
    private readonly BotOptions _options;
    private readonly IGameClient _client;
    private readonly CancellationTokenSource _cts = new();
    private Task? _loop;
    private bool _disposed;

    public BotEngine(BotOptions options, IGameClient client)
    {
        _options = options;
        _client = client;
    }

    public BotState State { get; private set; } = BotState.Stopped;

    public event EventHandler<string>? Log;

    public event EventHandler<BotState>? StateChanged;

    public bool Start()
    {
        if (State is BotState.Starting or BotState.Running)
        {
            return false;
        }

        SetState(BotState.Starting);

        if (!_client.TryAttach(_options.ProcessName))
        {
            Write($"process '{_options.ProcessName}' not found");
            SetState(BotState.Faulted);
            return false;
        }

        Write($"attached to '{_options.ProcessName}' as {_options.CharacterName}");
        SetState(BotState.Running);
        _loop = Task.Run(() => RunAsync(_cts.Token));
        return true;
    }

    public async Task StopAsync()
    {
        if (State != BotState.Running)
        {
            return;
        }

        SetState(BotState.Stopping);
        _cts.Cancel();

        if (_loop is not null)
        {
            try
            {
                await _loop.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        _client.Detach();
        Write("detached");
        SetState(BotState.Stopped);
    }

    private async Task RunAsync(CancellationToken token)
    {
        var interval = TimeSpan.FromMilliseconds(Math.Max(50, _options.TickIntervalMs));

        while (!token.IsCancellationRequested)
        {
            _client.Poll();
            Write($"{_client.CharacterName} hp={_client.HealthPercent}% mp={_client.ManaPercent}%");

            try
            {
                await Task.Delay(interval, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private void SetState(BotState state)
    {
        State = state;
        StateChanged?.Invoke(this, state);
    }

    private void Write(string message) => Log?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {message}");

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cts.Cancel();
        _cts.Dispose();
    }
}
