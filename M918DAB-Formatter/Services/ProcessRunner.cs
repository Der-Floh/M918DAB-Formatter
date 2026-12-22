using System.ComponentModel;
using System.Diagnostics;
using System.Text;

using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Services;

/// <summary>
/// Runs a process synchronously on the calling thread. Its error output needs a thread of the thread pool, so callers
/// that run several processes at once do it on dedicated threads instead of taking up the pool themselves.
/// </summary>
/// <param name="job">Ends the processes together with the app. Without it, they go on if the app ends unexpectedly.</param>
public sealed class ProcessRunner(KillOnCloseJob? job = null) : IProcessRunner
{
    private const int SuccessExitCode = 0;

    private readonly KillOnCloseJob? _job = job;

    public void Run(string executablePath, IReadOnlyList<string> arguments, Action<Stream> readOutput, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(executablePath))
            throw new ArgumentException("The executable path must not be empty.", nameof(executablePath));
        if (arguments is null)
            throw new ArgumentNullException(nameof(arguments));
        if (readOutput is null)
            throw new ArgumentNullException(nameof(readOutput));

        cancellationToken.ThrowIfCancellationRequested();
        using var process = new Process { StartInfo = CreateStartInfo(executablePath, CommandLine.Join(arguments)) };
        var errors = new StringBuilder();
        process.ErrorDataReceived += (_, e) => errors.AppendLine(e.Data);
        process.Start();
        _job?.TryAssign(process);
        process.BeginErrorReadLine();

        using (cancellationToken.Register(() => TryKill(process)))
        {
            readOutput(process.StandardOutput.BaseStream);
            process.WaitForExit();
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (process.ExitCode != SuccessExitCode)
            throw new ProcessFailedException(ErrorMessage(executablePath, process.ExitCode, errors.ToString()));
    }

    private static ProcessStartInfo CreateStartInfo(string executablePath, string arguments) => new(executablePath, arguments)
    {
        UseShellExecute = false,
        CreateNoWindow = true,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        StandardErrorEncoding = Encoding.UTF8,
    };

    private static string ErrorMessage(string executablePath, int exitCode, string errors)
    {
        var message = errors.Trim();
        return message.Length > 0 ? message : $"{Path.GetFileName(executablePath)} ended with exit code {exitCode}.";
    }

    private static void TryKill(Process process)
    {
        try
        {
            process.Kill();
        }
        catch (InvalidOperationException) { }
        catch (Win32Exception) { }
    }
}
