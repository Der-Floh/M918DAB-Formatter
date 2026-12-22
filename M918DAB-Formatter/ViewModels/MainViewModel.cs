using System.Windows.Input;
using System.Windows.Shell;

using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    public MainViewModel(SorterViewModel sorter, SplitterViewModel splitter, AboutInfo aboutInfo, IDialogs dialogs)
    {
        if (dialogs is null)
            throw new ArgumentNullException(nameof(dialogs));

        Sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));
        Splitter = splitter ?? throw new ArgumentNullException(nameof(splitter));
        Sorter.PropertyChanged += (_, _) => Raise(nameof(TaskbarState), nameof(TaskbarProgress));
        Splitter.PropertyChanged += (_, _) => Raise(nameof(TaskbarState), nameof(TaskbarProgress));
        AboutCommand = new RelayCommand(() => dialogs.ShowAbout(aboutInfo));
    }

    public ICommand AboutCommand { get; }

    public SorterViewModel Sorter { get; }

    public SplitterViewModel Splitter { get; }

    public ToolViewModel ShownTool => IsSorterShown ? Sorter : Splitter;

    public bool IsSorterShown
    {
        get;
        set
        {
            if (!Set(ref field, value))
                return;

            Raise(nameof(IsSplitterShown));
            if (IsSplitterShown)
                Splitter.FindFfmpeg();
        }
    } = true;

    public bool IsSplitterShown
    {
        get => !IsSorterShown;
        set => IsSorterShown = !value;
    }

    public bool IsRunning => RunningTools.Any();

    public double TaskbarProgress => RunningTools.Select(tool => tool.Progress).DefaultIfEmpty().Min();

    public TaskbarItemProgressState TaskbarState
    {
        get
        {
            if (!IsRunning)
                return TaskbarItemProgressState.None;

            return RunningTools.Any(tool => tool.IsIndeterminate) ? TaskbarItemProgressState.Indeterminate : TaskbarItemProgressState.Normal;
        }
    }

    private IEnumerable<ToolViewModel> RunningTools => new ToolViewModel[] { Sorter, Splitter }.Where(tool => tool.IsRunning);

    /// <returns>A task that completes once neither tool is working anymore.</returns>
    public Task StopAsync() => Task.WhenAll(Sorter.StopAsync(), Splitter.StopAsync());
}
