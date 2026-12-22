using System.Collections;
using System.ComponentModel;
using System.Windows.Input;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Services;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.ViewModels;

public sealed class SplitterViewModel : ToolViewModel
{
    private static readonly TimeSpan ProgressInterval = TimeSpan.FromMilliseconds(100);

    private readonly IFfmpegLocator _ffmpegLocator;
    private readonly IFfmpegInstaller _ffmpegInstaller;
    private readonly IAudioFileCollector _fileCollector;
    private readonly IAudioReader _audioReader;
    private readonly IAudioSplitter _splitter;
    private readonly IDialogs _dialogs;

    public SplitterViewModel(IFfmpegLocator ffmpegLocator, IFfmpegInstaller ffmpegInstaller, IAudioFileCollector fileCollector, IAudioReader audioReader, IAudioSplitter splitter, SettingsViewModel settings, IDialogs dialogs) : base(StatusTexts.AddFiles)
    {
        _ffmpegLocator = ffmpegLocator ?? throw new ArgumentNullException(nameof(ffmpegLocator));
        _ffmpegInstaller = ffmpegInstaller ?? throw new ArgumentNullException(nameof(ffmpegInstaller));
        _fileCollector = fileCollector ?? throw new ArgumentNullException(nameof(fileCollector));
        _audioReader = audioReader ?? throw new ArgumentNullException(nameof(audioReader));
        _splitter = splitter ?? throw new ArgumentNullException(nameof(splitter));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));

        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        Settings.PropertyChanged += Settings_PropertyChanged;
        Cover = new CoverViewModel(audioReader);
        Files.CollectionChanged += (_, _) => OnFilesChanged();

        AddFilesCommand = new RelayCommand(async () => await AddFilesAsync(), () => CanDrop);
        AddFolderCommand = new RelayCommand(async () => await AddFolderAsync(), () => CanDrop);
        RemoveCommand = new RelayCommand(RemoveSelected, () => !IsBusy && SelectedRows.Count > 0);
        ClearCommand = new RelayCommand(Clear, () => !IsBusy && HasFiles);
        ShowInFolderCommand = new RelayCommand(ShowInFolder, () => SelectedRows.Count == 1);
        InstallFfmpegCommand = new RelayCommand(async () => await InstallFfmpegAsync(), () => !IsBusy);
        DownloadFfmpegCommand = new RelayCommand(_dialogs.OpenFfmpegDownload);
        FindFfmpegCommand = new RelayCommand(FindFfmpeg);
    }

    public ICommand AddFilesCommand { get; }

    public ICommand AddFolderCommand { get; }

    public ICommand RemoveCommand { get; }

    public ICommand ClearCommand { get; }

    public ICommand ShowInFolderCommand { get; }

    public ICommand InstallFfmpegCommand { get; }

    public ICommand DownloadFfmpegCommand { get; }

    public ICommand FindFfmpegCommand { get; }

    public SettingsViewModel Settings { get; }

    public CoverViewModel Cover { get; }

    public AudioRowCollection Files { get; } = [];

    public bool HasFiles => Files.Count > 0;

    /// <summary>The selected <see cref="AudioRow"/>s. The list view keeps this collection up to date.</summary>
    public IList SelectedRows { get; set; } = new List<AudioRow>();

    /// <summary>The row whose details are shown.</summary>
    public AudioRow? Selected
    {
        get;
        set
        {
            if (!Set(ref field, value))
                return;

            Raise(nameof(HasSelection));
            _ = Cover.ShowFirstAsync(Ffmpeg, value);
        }
    }

    public bool HasSelection => Selected is not null;

    public bool IsFfmpegMissing { get; private set => Set(ref field, value); }

    public override bool CanDrop => !IsBusy && Ffmpeg is not null;

    protected override bool CanRun => HasFiles && Ffmpeg is not null;

    private FfmpegTools? Ffmpeg { get; set; }

    private TimeSpan PartLength => TimeSpan.FromMinutes(Settings.PartMinutes);

    public void FindFfmpeg()
    {
        Ffmpeg ??= _ffmpegLocator.Find();
        IsFfmpegMissing = Ffmpeg is null;
        CommandManager.InvalidateRequerySuggested();
    }

    public override async Task DropAsync(IReadOnlyList<string> paths)
    {
        if (paths is null)
            throw new ArgumentNullException(nameof(paths));

        if (paths.Count > 0 && CanDrop)
            await WorkAsync(Activity.Adding, cancellationToken => AddAsync(paths, cancellationToken));
    }

    protected override async Task RunAsync()
    {
        var failedCount = 0;
        await WorkAsync(Activity.Running, async cancellationToken => failedCount = await SplitWaitingAsync(cancellationToken));
        if (failedCount > 0)
            _dialogs.WarnAboutFailedSplits(failedCount);
    }

    private async Task InstallFfmpegAsync()
    {
        string? error = null;
        await WorkAsync(Activity.Installing, async cancellationToken => error = await InstallFfmpegAsync(cancellationToken));
        if (error is not null)
            _dialogs.ShowInstallError(error);
    }

    /// <summary>
    /// Installs FFmpeg and looks for it afterwards. Only that counts, because winget also reports an error if FFmpeg is
    /// installed already.
    /// </summary>
    /// <returns>Why FFmpeg isn't there, or <see langword="null"/> if it is or the installation was stopped.</returns>
    private async Task<string?> InstallFfmpegAsync(CancellationToken cancellationToken)
    {
        IsIndeterminate = true;
        ShowStatus(StatusTexts.InstallingFfmpeg);
        var error = await RunInstallerAsync(cancellationToken);
        FindFfmpeg();
        if (!IsFfmpegMissing)
        {
            ShowStatus(StatusTexts.FfmpegInstalled, StatusKind.Success);
            return null;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            ShowStatus(StatusTexts.InstallStopped);
            return null;
        }

        ShowStatus(StatusTexts.FfmpegNotInstalled, StatusKind.Error);
        return error ?? StatusTexts.FfmpegNotFound;
    }

    /// <returns>What went wrong, or <see langword="null"/> if winget reported no error or was stopped.</returns>
    private async Task<string?> RunInstallerAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Run(() => _ffmpegInstaller.Install(cancellationToken), cancellationToken);
            return null;
        }
        catch (OperationCanceledException)
        {
            return null;
        }
        catch (ProcessFailedException ex)
        {
            return ex.Message;
        }
        catch (Win32Exception ex)
        {
            return StatusTexts.WingetNotStarted(ex.Message);
        }
    }

    private void Settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SettingsViewModel.PartMinutes))
            return;

        foreach (var row in Files)
            row.PlanParts(PartLength);
        Progress = 0;
        ShowPlan();
    }

    private void OnFilesChanged()
    {
        Raise(nameof(HasFiles));
        CommandManager.InvalidateRequerySuggested();
    }

    private async Task AddFilesAsync()
    {
        var files = _dialogs.SelectAudioFiles(Settings.AudioFolder);
        if (files.Count == 0)
            return;

        Settings.AudioFolder = Path.GetDirectoryName(files[0]) ?? string.Empty;
        await DropAsync(files);
    }

    private async Task AddFolderAsync()
    {
        if (_dialogs.SelectAudioFolder(Settings.AudioFolder) is not { } folder)
            return;

        Settings.AudioFolder = folder;
        await DropAsync([folder]);
    }

    private async Task AddAsync(IReadOnlyList<string> paths, CancellationToken cancellationToken)
    {
        Progress = 0;
        IsIndeterminate = true;
        ShowStatus(StatusTexts.Searching);
        try
        {
            var progress = new ThrottledProgress<int>(new Progress<int>(count => ShowStatus(StatusTexts.Found(count))), ProgressInterval);
            var collected = await Task.Run(() => _fileCollector.Collect(paths, progress, cancellationToken), cancellationToken);
            var rows = await ReadRowsAsync(collected.Files, cancellationToken);
            var added = Files.AddRows(rows);
            Selected ??= Files.FirstOrDefault();

            var skipped = collected.SkippedCount + collected.Files.Count - rows.Count;
            if (added == rows.Count && added > 0 && skipped == 0)
                ShowPlan();
            else
                ShowStatus(StatusTexts.Added(added, rows.Count - added, skipped));
        }
        catch (OperationCanceledException)
        {
            ShowStatus(StatusTexts.AddingStopped);
        }
        catch (Win32Exception ex)
        {
            ShowStatus(ex.Message, StatusKind.Error);
        }
    }

    private async Task<IReadOnlyList<AudioRow>> ReadRowsAsync(IReadOnlyList<AudioFile> files, CancellationToken cancellationToken)
    {
        var ffmpeg = Ffmpeg!;
        var doneCount = 0;
        ShowStatus(StatusTexts.ReadingDetails(doneCount, files.Count));
        using var processSlots = new SemaphoreSlim(Environment.ProcessorCount);
        var rows = await Task.WhenAll(files.Select(ReadRowAsync));
        return [.. rows.OfType<AudioRow>()];

        async Task<AudioRow?> ReadRowAsync(AudioFile file)
        {
            await processSlots.WaitAsync(cancellationToken);
            try
            {
                var details = await Task.Factory.StartNew(() => _audioReader.ReadDetails(ffmpeg, file.FullPath, cancellationToken), cancellationToken, TaskCreationOptions.LongRunning, TaskScheduler.Default);
                ShowStatus(StatusTexts.ReadingDetails(++doneCount, files.Count));
                return details is null ? null : new AudioRow(file, details, PartLength);
            }
            finally
            {
                processSlots.Release();
            }
        }
    }

    private void RemoveSelected()
    {
        List<AudioRow> rows = [.. SelectedRows.Cast<AudioRow>()];
        SelectedRows.Clear();
        Files.RemoveRows(rows);
        Selected ??= Files.FirstOrDefault();
        ShowPlan();
    }

    private void Clear()
    {
        Files.Clear();
        Progress = 0;
        ShowPlan();
    }

    private void ShowInFolder() => IOHelper.ShowInExplorer(((AudioRow)SelectedRows[0]).File.FullPath);

    /// <returns>The number of files that couldn't be split, or 0 if the split was stopped.</returns>
    private async Task<int> SplitWaitingAsync(CancellationToken cancellationToken)
    {
        List<AudioRow> rows = [.. Files.Where(row => row.NeedsSplit)];
        if (rows.Count == 0)
        {
            ShowStatus(StatusTexts.NothingToSplit);
            return 0;
        }

        Progress = 0;
        foreach (var row in rows)
        {
            row.SetStatus(SplitStatus.Waiting);
            row.IsQueued = true;
        }

        try
        {
            await SplitAllAsync(rows, cancellationToken);
            Progress = 1;
            var split = SplitOf(rows);
            var failedCount = rows.Count - split.Count;
            ShowStatus(StatusTexts.SplitFinished(split.Count, split.Sum(row => row.Plan.PartCount), failedCount), failedCount > 0 ? StatusKind.Error : StatusKind.Success);
            return failedCount;
        }
        catch (OperationCanceledException)
        {
            ShowStatus(StatusTexts.SplitStopped(SplitOf(rows).Count));
            return 0;
        }
        finally
        {
            foreach (var row in rows)
                row.IsQueued = false;
        }
    }

    /// <summary>Splits one file after the other: the drive is what limits the speed, and a stick gets the parts in order.</summary>
    private async Task SplitAllAsync(IReadOnlyList<AudioRow> rows, CancellationToken cancellationToken)
    {
        var totalSeconds = rows.Sum(row => row.Details.Duration.TotalSeconds);
        var doneSeconds = 0d;
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var seconds = row.Details.Duration.TotalSeconds;
            ShowStatus(StatusTexts.Splitting(row.Name, i + 1, rows.Count));
            await SplitOneAsync(row, fraction => Progress = (doneSeconds + fraction * seconds) / totalSeconds, cancellationToken);
            doneSeconds += seconds;
            Progress = doneSeconds / totalSeconds;
        }
    }

    private async Task SplitOneAsync(AudioRow row, Action<double> showProgress, CancellationToken cancellationToken)
    {
        var ffmpeg = Ffmpeg!;
        var progress = new ThrottledProgress<double>(new Progress<double>(showProgress), ProgressInterval);
        row.SetStatus(SplitStatus.Splitting);
        try
        {
            await Task.Run(() => _splitter.Split(ffmpeg, row.File.FullPath, row.Plan, progress, cancellationToken), cancellationToken);
            row.SetStatus(SplitStatus.Split);
        }
        catch (OperationCanceledException)
        {
            row.SetStatus(SplitStatus.Stopped);
            throw;
        }
        catch (Exception ex) when (ex is ProcessFailedException or Win32Exception or IOException or UnauthorizedAccessException)
        {
            row.SetStatus(SplitStatus.Failed, ex.Message);
        }
    }

    private static IReadOnlyList<AudioRow> SplitOf(IEnumerable<AudioRow> rows) => [.. rows.Where(row => row.Status == SplitStatus.Split)];

    private void ShowPlan() => ShowStatus(HasFiles
        ? StatusTexts.Plan(Files.Count, Files.Where(row => row.Plan.IsSplitNeeded).Sum(row => row.Plan.PartCount))
        : StatusTexts.AddFiles);
}
