using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public interface IAudioFileCollector
{
    /// <summary>
    /// Turns dropped or picked paths into audio files. Folders are searched recursively for the usual audio formats;
    /// files that were picked themselves are taken whatever their format. Missing files and folders that can't be read
    /// are counted as skipped.
    /// </summary>
    /// <param name="progress">Gets the number of audio files found so far, after each file.</param>
    /// <exception cref="OperationCanceledException">The search was stopped.</exception>
    CollectedFiles Collect(IEnumerable<string> paths, IProgress<int>? progress = null, CancellationToken cancellationToken = default);
}
