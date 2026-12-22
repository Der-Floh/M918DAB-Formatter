namespace M918DAB_Formatter.Services;

public sealed class FfmpegInstaller(IProcessRunner processRunner) : IFfmpegInstaller
{
    private const string Winget = "winget.exe";
    private const int ReasonLineCount = 3;

    private static readonly string[] InstallArguments =
    [
        "install", "--id", "Gyan.FFmpeg", "--exact", "--source", "winget",
        "--accept-package-agreements", "--accept-source-agreements", "--disable-interactivity",
    ];

    private static readonly char[] ProgressBarCharacters = ['█', '▒'];

    private readonly IProcessRunner _processRunner = processRunner ?? throw new ArgumentNullException(nameof(processRunner));

    public void Install(CancellationToken cancellationToken = default)
    {
        var output = string.Empty;
        try
        {
            _processRunner.Run(Winget, InstallArguments, stream => output = new StreamReader(stream).ReadToEnd(), cancellationToken);
        }
        catch (ProcessFailedException) when (ReasonIn(output) is { Length: > 0 } reason)
        {
            throw new ProcessFailedException(reason);
        }
    }

    private static string ReasonIn(string output)
    {
        var messages = output.Split('\r', '\n').Select(line => line.Trim()).Where(IsMessage).ToList();
        return string.Join(Environment.NewLine, messages.Skip(messages.Count - ReasonLineCount));
    }

    /// <summary>Older versions of winget draw their progress between the messages: a spinner, or a bar with the size of the download.</summary>
    private static bool IsMessage(string line) => line.Any(char.IsLetter) && line.IndexOfAny(ProgressBarCharacters) < 0;
}
