using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public interface IAudioSplitter
{
    /// <summary>
    /// Cuts a file into numbered parts next to it, replacing parts with the same names. The audio is copied, not
    /// re-encoded. A split that fails or is stopped leaves no parts behind.
    /// </summary>
    /// <param name="progress">Gets the share of the file that's done, from 0 to 1.</param>
    /// <exception cref="OperationCanceledException">The split was stopped.</exception>
    /// <exception cref="ProcessFailedException">FFmpeg reported an error.</exception>
    /// <exception cref="System.ComponentModel.Win32Exception">FFmpeg couldn't be started.</exception>
    /// <exception cref="IOException">The parts couldn't be written.</exception>
    /// <exception cref="UnauthorizedAccessException">The parts couldn't be written.</exception>
    void Split(FfmpegTools tools, string path, SplitPlan plan, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
