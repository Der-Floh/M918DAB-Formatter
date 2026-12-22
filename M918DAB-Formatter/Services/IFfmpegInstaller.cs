namespace M918DAB_Formatter.Services;

public interface IFfmpegInstaller
{
    /// <summary>Installs FFmpeg with winget, the package manager of Windows, and returns once that has finished.</summary>
    /// <exception cref="OperationCanceledException">The installation was cancelled.</exception>
    /// <exception cref="ProcessFailedException">winget ended with an error. The message is what it said last.</exception>
    /// <exception cref="System.ComponentModel.Win32Exception">winget couldn't be started.</exception>
    void Install(CancellationToken cancellationToken = default);
}
