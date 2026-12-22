using System.Windows.Input;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Services;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.ViewModels;

public sealed class SorterViewModel : ToolViewModel
{
    private static readonly TimeSpan ProgressInterval = TimeSpan.FromMilliseconds(100);

    private readonly IDriveReader _driveReader;
    private readonly IFolderSorter _sorter;
    private readonly SettingsViewModel _settings;
    private readonly IDialogs _dialogs;
    private readonly RestartableTask _reading = new();

    public SorterViewModel(IDriveReader driveReader, IFolderSorter sorter, SettingsViewModel settings, IDialogs dialogs) : base(StatusTexts.SelectFolder)
    {
        _driveReader = driveReader ?? throw new ArgumentNullException(nameof(driveReader));
        _sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));

        SelectFolderCommand = new RelayCommand(async () => await SelectFolderAsync(), () => !IsBusy);
        ReloadCommand = new RelayCommand(async () => await ReadAsync(), () => !IsBusy && _settings.SortFolder.Length > 0);
    }

    public ICommand SelectFolderCommand { get; }

    public ICommand ReloadCommand { get; }

    /// <summary>The root of the folder tree as the only item, or nothing while no folder is shown.</summary>
    public IReadOnlyList<FolderNode> Nodes
    {
        get;
        private set
        {
            Set(ref field, value);
            Raise(nameof(HasFolder), nameof(Subfolder));
            CommandManager.InvalidateRequerySuggested();
        }
    } = [];

    public bool HasFolder => Nodes.Count > 0;

    /// <summary>The path of the shown folder, or <see langword="null"/> if it's a whole drive.</summary>
    public string? Subfolder => Nodes.FirstOrDefault(node => node.Kind == NodeKind.Folder)?.FullPath;

    public DriveDetails? Drive
    {
        get;
        private set
        {
            Set(ref field, value);
            Raise(nameof(DriveHint));
        }
    }

    public string? DriveHint => Drive is null ? null : StatusTexts.DriveHint(Drive);

    /// <summary>What's in the folder, or <see langword="null"/> if the M-918DAB can't read the drive.</summary>
    public ScannedFolder? Contents { get; private set => Set(ref field, value); }

    public override bool CanDrop => !IsBusy;

    protected override bool CanRun => HasFolder && Drive is { IsReadable: true };

    public async Task OpenLastFolderAsync()
    {
        if (_settings.SortFolder.Length > 0)
            await ReadAsync();
    }

    public override async Task DropAsync(IReadOnlyList<string> paths)
    {
        if (paths is null)
            throw new ArgumentNullException(nameof(paths));

        if (paths.FirstOrDefault(Directory.Exists) is { } folder)
            await OpenAsync(folder);
        else
            ShowStatus(StatusTexts.NotAFolder, StatusKind.Error);
    }

    protected override async Task RunAsync()
    {
        var folder = Nodes[0].FullPath;
        var result = new SortResult(SortEnd.Stopped);
        await WorkAsync(Activity.Running, async cancellationToken =>
        {
            await _reading.StopAsync();
            result = await SortAsync(folder, cancellationToken);
        });

        if (result.Error is { } error)
        {
            ShowStatus(StatusTexts.SortFailed, StatusKind.Error);
            _dialogs.ShowSortError(error);
        }

        await ReadAsync(result);
    }

    private async Task SelectFolderAsync()
    {
        if (_dialogs.SelectFolderToSort(_settings.SortFolder) is { } folder)
            await OpenAsync(folder);
    }

    private Task OpenAsync(string folder)
    {
        _settings.SortFolder = folder;
        Clear();
        return ReadAsync();
    }

    private void Clear()
    {
        Nodes = [];
        Drive = null;
        Contents = null;
        Progress = 0;
    }

    private Task ReadAsync(SortResult? finishedSort = null) => _reading.RestartAsync(cancellationToken => ReadAsync(finishedSort, cancellationToken));

    private async Task ReadAsync(SortResult? finishedSort, CancellationToken cancellationToken)
    {
        var folder = _settings.SortFolder;
        IsIndeterminate = true;
        ShowStatus(StatusTexts.Reading);
        try
        {
            if (!await Task.Run(() => Directory.Exists(folder), cancellationToken))
            {
                Clear();
                ShowStatus(StatusTexts.FolderNotFound(folder), StatusKind.Error);
                return;
            }

            var drive = await Task.Run(() => _driveReader.ReadDrive(folder), cancellationToken);
            if (drive.IsReadable)
                await ShowOrderAsync(folder, drive, finishedSort, cancellationToken);
            else
                ShowUnreadable(folder, drive);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Clear();
            ShowStatus(ex.Message, StatusKind.Error);
        }
        finally
        {
            IsIndeterminate = false;
        }
    }

    private async Task ShowOrderAsync(string folder, DriveDetails drive, SortResult? finishedSort, CancellationToken cancellationToken)
    {
        var progress = new ThrottledProgress<int>(new Progress<int>(count => ShowStatus(StatusTexts.ReadingFiles(count))), ProgressInterval);
        var contents = await Task.Run(() => _driveReader.ReadFolder(folder, progress, cancellationToken), cancellationToken);
        Drive = drive;
        Contents = contents;
        Nodes = [FolderTree.Of(contents, NameOf(folder, drive), KindOf(folder), ExpandedFolders(contents.FullPath))];

        if (finishedSort?.End != SortEnd.Finished)
            Progress = 0;

        ShowStatus(StatusTexts.Order(contents, finishedSort?.End), StatusKindOf(contents, finishedSort));
        if (finishedSort?.End == SortEnd.Finished && contents.UnorderedCount > 0)
            _dialogs.WarnAboutUnsortedFolders(contents.UnorderedCount, finishedSort.UnmovedCount);
    }

    private void ShowUnreadable(string folder, DriveDetails drive)
    {
        var directory = new DirectoryInfo(folder);
        Drive = drive;
        Contents = null;
        Nodes = [FolderTree.OnDisk(directory, NameOf(folder, drive), KindOf(folder), ExpandedFolders(directory.FullName))];
        ShowStatus(StatusTexts.CannotSort, StatusKind.Error);
    }

    /// <summary>The folders that were open before reading again. A folder that wasn't shown yet starts with its first level open.</summary>
    private HashSet<string> ExpandedFolders(string root)
    {
        var isShownAlready = HasFolder && string.Equals(Nodes[0].FullPath, root, StringComparison.OrdinalIgnoreCase);
        return new HashSet<string>(isShownAlready ? Nodes[0].ExpandedFolders() : [root], StringComparer.OrdinalIgnoreCase);
    }

    private async Task<SortResult> SortAsync(string folder, CancellationToken cancellationToken)
    {
        Progress = 0;
        IsIndeterminate = true;
        ShowStatus(StatusTexts.PreparingSort);
        var progress = new ThrottledProgress<double>(new Progress<double>(ShowProgress), ProgressInterval);
        try
        {
            var unmovedCount = await Task.Run(() => _sorter.Sort(folder, progress, cancellationToken), cancellationToken);
            Progress = 1;
            return new SortResult(SortEnd.Finished, unmovedCount);
        }
        catch (OperationCanceledException)
        {
            return new SortResult(SortEnd.Stopped);
        }
        catch (Exception ex)
        {
            return new SortResult(SortEnd.Failed, Error: ex.Message);
        }
    }

    private void ShowProgress(double fraction)
    {
        IsIndeterminate = false;
        Progress = fraction;
        ShowStatus(StatusTexts.Sorting(fraction));
    }

    private static StatusKind StatusKindOf(ScannedFolder contents, SortResult? finishedSort)
    {
        if (finishedSort?.End == SortEnd.Failed || contents.HasLeftovers)
            return StatusKind.Error;
        if (contents.UnorderedCount == 0)
            return StatusKind.Success;

        return finishedSort?.End == SortEnd.Finished ? StatusKind.Error : StatusKind.Neutral;
    }

    private static string NameOf(string folder, DriveDetails drive) => IsDriveRoot(folder) ? drive.Name : new DirectoryInfo(folder).Name;

    private static NodeKind KindOf(string folder) => IsDriveRoot(folder) ? NodeKind.Drive : NodeKind.Folder;

    private static bool IsDriveRoot(string folder) => new DirectoryInfo(folder).Parent is null;
}
