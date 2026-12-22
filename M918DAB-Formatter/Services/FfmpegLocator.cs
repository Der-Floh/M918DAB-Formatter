using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public sealed class FfmpegLocator : IFfmpegLocator
{
    private const string PathVariable = "PATH";

    // The app only gets the PATH as it was when it started. User and Machine come from the registry, where an
    // installer that ran in the meantime has already added its folder.
    private static readonly EnvironmentVariableTarget[] PathTargets =
        [EnvironmentVariableTarget.Process, EnvironmentVariableTarget.User, EnvironmentVariableTarget.Machine];

    public FfmpegTools? Find()
    {
        List<string> folders = [AppDomain.CurrentDomain.BaseDirectory, .. PathTargets.SelectMany(FoldersOnPath)];
        return Locate("ffmpeg.exe", folders) is { } ffmpeg && Locate("ffprobe.exe", folders) is { } ffprobe
            ? new FfmpegTools(ffmpeg, ffprobe)
            : null;
    }

    private static IEnumerable<string> FoldersOnPath(EnvironmentVariableTarget target) =>
        (Environment.GetEnvironmentVariable(PathVariable, target) ?? string.Empty)
            .Split(Path.PathSeparator)
            .Select(folder => Environment.ExpandEnvironmentVariables(folder.Trim().Trim('"')))
            .Where(IsUsable);

    private static bool IsUsable(string folder) => folder.IndexOfAny(Path.GetInvalidPathChars()) < 0 && Path.IsPathRooted(folder);

    private static string? Locate(string fileName, IEnumerable<string> folders) =>
        folders.Select(folder => Path.Combine(folder, fileName)).FirstOrDefault(File.Exists);
}
