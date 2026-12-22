using System.Windows.Input;

namespace M918DAB_Formatter.ViewModels;

/// <summary>What the pages of both tools have in common: status, progress, the button that starts and stops, and dropping files.</summary>
public abstract class ToolViewModel : ObservableObject
{
    private CancellationTokenSource? _cancellation;
    private Task _workTask = Task.CompletedTask;

    protected ToolViewModel(string status)
    {
        StatusText = status;
        RunOrStopCommand = new RelayCommand(async () => await RunOrStopAsync(), () => IsBusy ? _cancellation is { IsCancellationRequested: false } : CanRun);
    }

    public ICommand RunOrStopCommand { get; }

    public Activity Activity
    {
        get;
        private set
        {
            if (Set(ref field, value))
                Raise(nameof(IsBusy), nameof(IsRunning));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool IsBusy => Activity != Activity.None;

    /// <summary>Whether something is going on that shouldn't be stopped by accident, unlike adding files.</summary>
    public bool IsRunning => Activity is Activity.Installing or Activity.Running;

    public double Progress { get; protected set => Set(ref field, value); }

    /// <summary>Whether work is going on whose end can't be told yet.</summary>
    public bool IsIndeterminate { get; protected set => Set(ref field, value); }

    public string StatusText { get; private set => Set(ref field, value); }

    public StatusKind StatusKind { get; private set => Set(ref field, value); }

    /// <summary>Whether something that can be dropped is being dragged over the window.</summary>
    public bool IsDropTarget { get; set => Set(ref field, value); }

    public abstract bool CanDrop { get; }

    protected abstract bool CanRun { get; }

    public abstract Task DropAsync(IReadOnlyList<string> paths);

    /// <returns>A task that completes once the work has ended.</returns>
    public Task StopAsync()
    {
        _cancellation?.Cancel();
        CommandManager.InvalidateRequerySuggested();
        return _workTask;
    }

    protected abstract Task RunAsync();

    protected Task WorkAsync(Activity activity, Func<CancellationToken, Task> work) => _workTask = WorkUntilDoneAsync(activity, work);

    protected void ShowStatus(string text, StatusKind kind = StatusKind.Neutral)
    {
        StatusKind = kind;
        StatusText = text;
    }

    private async Task RunOrStopAsync()
    {
        if (IsBusy)
            await StopAsync();
        else
            await RunAsync();
    }

    private async Task WorkUntilDoneAsync(Activity activity, Func<CancellationToken, Task> work)
    {
        using var cancellation = _cancellation = new CancellationTokenSource();
        Activity = activity;
        try
        {
            await work(cancellation.Token);
        }
        finally
        {
            _cancellation = null;
            IsIndeterminate = false;
            Activity = Activity.None;
        }
    }
}
