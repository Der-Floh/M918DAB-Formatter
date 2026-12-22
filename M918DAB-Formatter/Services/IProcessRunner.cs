namespace M918DAB_Formatter.Services;

public interface IProcessRunner
{
    /// <summary>
    /// Runs a console program without a window and passes its standard output to <paramref name="readOutput"/> while
    /// it runs. Cancelling kills the process.
    /// </summary>
    /// <exception cref="OperationCanceledException">The process was cancelled.</exception>
    /// <exception cref="ProcessFailedException">The program ended with an error.</exception>
    /// <exception cref="System.ComponentModel.Win32Exception">The program couldn't be started.</exception>
    void Run(string executablePath, IReadOnlyList<string> arguments, Action<Stream> readOutput, CancellationToken cancellationToken = default);
}
