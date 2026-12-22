using System.Windows.Input;
using System.Windows.Media;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Services;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.ViewModels;

/// <summary>Pages through the covers of the selected file. Each one is only read when it's shown.</summary>
public sealed class CoverViewModel : ObservableObject
{
    private readonly IAudioReader _audioReader;
    private readonly RestartableTask _reading = new();
    private FfmpegTools? _tools;
    private AudioRow? _row;
    private int _index;

    public CoverViewModel(IAudioReader audioReader)
    {
        _audioReader = audioReader ?? throw new ArgumentNullException(nameof(audioReader));
        PreviousCommand = new RelayCommand(async () => await ShowAsync(_index - 1), () => _index > 0);
        NextCommand = new RelayCommand(async () => await ShowAsync(_index + 1), () => _index < Count - 1);
    }

    public ICommand PreviousCommand { get; }

    public ICommand NextCommand { get; }

    public ImageSource? Image { get; private set => Set(ref field, value); }

    public bool HasSeveral => Count > 1;

    public string Position => $"{_index + 1} / {Count}";

    private int Count => _row?.Details.CoverStreams.Count ?? 0;

    public async Task ShowFirstAsync(FfmpegTools? tools, AudioRow? row)
    {
        _tools = tools;
        _row = row;
        Image = null;
        await ShowAsync(0);
    }

    private Task ShowAsync(int index)
    {
        _index = index;
        Raise(nameof(HasSeveral), nameof(Position));
        return _reading.RestartAsync(ReadAsync);
    }

    private async Task ReadAsync(CancellationToken cancellationToken)
    {
        if (_tools is not { } tools || _row is not { } row || Count == 0)
            return;

        var stream = row.Details.CoverStreams[_index];
        try
        {
            Image = await Task.Run(() => _audioReader.ReadCover(tools, row.File.FullPath, stream, cancellationToken), cancellationToken);
        }
        catch (OperationCanceledException) { }
    }
}
