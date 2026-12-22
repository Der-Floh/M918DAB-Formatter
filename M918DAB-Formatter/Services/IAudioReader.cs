using System.Windows.Media;

using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public interface IAudioReader
{
    /// <returns>The details, or <see langword="null"/> if FFmpeg can't read the file or it has no audio.</returns>
    /// <exception cref="System.ComponentModel.Win32Exception">ffprobe couldn't be started.</exception>
    AudioDetails? ReadDetails(FfmpegTools tools, string path, CancellationToken cancellationToken = default);

    /// <returns>The cover, or <see langword="null"/> if it can't be shown.</returns>
    ImageSource? ReadCover(FfmpegTools tools, string path, int stream, CancellationToken cancellationToken = default);
}
