namespace M918DAB_Formatter.Utils;

/// <summary>Runs one task at a time: starting the next one stops the one before it and waits for its end.</summary>
internal sealed class RestartableTask
{
    private CancellationTokenSource _cancellation = new();
    private Task _current = Task.CompletedTask;

    public Task RestartAsync(Func<CancellationToken, Task> run)
    {
        _cancellation.Cancel();
        _cancellation = new CancellationTokenSource();
        return _current = RunAfterAsync(_current, run, _cancellation.Token);
    }

    /// <returns>A task that completes once nothing is running anymore.</returns>
    public Task StopAsync()
    {
        _cancellation.Cancel();
        return _current;
    }

    private static async Task RunAfterAsync(Task previous, Func<CancellationToken, Task> run, CancellationToken cancellationToken)
    {
        await Task.WhenAny(previous);
        if (!cancellationToken.IsCancellationRequested)
            await run(cancellationToken);
    }
}
