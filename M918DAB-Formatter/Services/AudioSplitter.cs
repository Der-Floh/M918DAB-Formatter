using System.Globalization;
using System.Text.RegularExpressions;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Services;

public sealed class AudioSplitter(IProcessRunner processRunner) : IAudioSplitter
{
    private const string TempFolderPrefix = "~split-";
    private const int TempFolderSuffixLength = 8;
    private const int MinNumberLength = 2;
    private const string PositionKey = "out_time_us=";
    private const double MicrosecondsPerSecond = 1_000_000;

    /// <summary>The start of a message that tells which part of FFmpeg it's from, such as "[mp3 @ 000001f2a3b4c5d0] ".</summary>
    private static readonly Regex MessageSource = new(@"^\[[^\]]+ @ [^\]]+\] ", RegexOptions.Multiline);

    private readonly IProcessRunner _processRunner = processRunner ?? throw new ArgumentNullException(nameof(processRunner));

    public void Split(FfmpegTools tools, string path, SplitPlan plan, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        if (tools is null)
            throw new ArgumentNullException(nameof(tools));
        if (string.IsNullOrEmpty(path))
            throw new ArgumentException("The path must not be empty.", nameof(path));
        if (plan is null)
            throw new ArgumentNullException(nameof(plan));

        var folder = Path.GetDirectoryName(path)!;
        var tempFolder = Path.Combine(folder, TempFolderPrefix + Guid.NewGuid().ToString("N").Substring(0, TempFolderSuffixLength));
        Directory.CreateDirectory(tempFolder);
        try
        {
            _processRunner.Run(tools.Ffmpeg, Arguments(path, plan, tempFolder), output => ReportProgress(output, plan, progress), cancellationToken);
            MoveParts(tempFolder, folder);
        }
        catch (ProcessFailedException ex)
        {
            throw new ProcessFailedException(MessageSource.Replace(ex.Message, string.Empty));
        }
        finally
        {
            FileHelper.TryDeleteDirectory(tempFolder);
        }
    }

    private static IReadOnlyList<string> Arguments(string path, SplitPlan plan, string outputFolder) =>
    [
        "-v", "error", "-nostdin", "-nostats", "-progress", "pipe:1",
        "-i", path,
        "-map", "0",
        "-f", "segment",
        "-segment_time", plan.PartLength.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture),
        "-segment_start_number", "1",
        "-reset_timestamps", "1",
        "-c", "copy",
        Path.Combine(EscapePattern(outputFolder), $"%0{NumberLength(plan)}d - {EscapePattern(Path.GetFileName(path))}"),
    ];

    private static int NumberLength(SplitPlan plan) => Math.Max(MinNumberLength, plan.PartCount.ToString(CultureInfo.InvariantCulture).Length);

    private static string EscapePattern(string text) => text.Replace("%", "%%");

    private static void ReportProgress(Stream output, SplitPlan plan, IProgress<double>? progress)
    {
        var duration = plan.PartLength.TotalSeconds * (plan.PartCount - 1) + plan.LastPartLength.TotalSeconds;
        using var reader = new StreamReader(output);
        while (reader.ReadLine() is { } line)
        {
            if (line.StartsWith(PositionKey, StringComparison.Ordinal) && long.TryParse(line.Substring(PositionKey.Length), out var position))
                progress?.Report(Math.Max(0, Math.Min(1, position / MicrosecondsPerSecond / duration)));
        }
    }

    private static void MoveParts(string source, string target)
    {
        foreach (var part in Directory.GetFiles(source).OrderBy(Path.GetFileName, NaturalFileNameComparer.Instance))
        {
            var destination = Path.Combine(target, Path.GetFileName(part));
            File.Delete(destination);
            File.Move(part, destination);
        }
    }
}
