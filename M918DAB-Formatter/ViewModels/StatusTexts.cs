using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.ViewModels;

internal static class StatusTexts
{
    public const string SelectFolder = "Select a USB drive or folder to get started.";
    public const string NotAFolder = "Only drives and folders can be sorted.";
    public const string Reading = "Reading the drive...";
    public const string CannotSort = "Only FAT16 and FAT32 drives can be sorted.";
    public const string PreparingSort = "Preparing...";
    public const string SortFailed = "The sort didn't finish.";
    public const string Interrupted = "An earlier sort was interrupted. Sort again to put everything back in place.";

    public const string InstallingFfmpeg = "Downloading and installing FFmpeg. This can take a few minutes...";
    public const string FfmpegInstalled = "FFmpeg is installed. " + AddFiles;
    public const string FfmpegNotInstalled = "FFmpeg couldn't be installed.";
    public const string InstallStopped = "Stopped. FFmpeg isn't installed.";
    public const string FfmpegNotFound = "winget has finished, but ffmpeg.exe and ffprobe.exe still can't be found.";

    public const string AddFiles = "Add audio files to get started.";
    public const string Searching = "Looking for audio files...";
    public const string AddingStopped = "Stopped. No files were added.";
    public const string NothingToSplit = "Nothing left to split. Change the part length or add more files.";

    public static string FolderNotFound(string folder) => $"{folder} wasn't found. Plug in the drive and click Reload, or select another folder.";

    public static string DriveHint(DriveDetails drive) => drive switch
    {
        { IsReadable: true } => "The M-918DAB can read this drive.",
        { IsRemovable: true } => "The M-918DAB only reads FAT16 and FAT32. Back up the music, reformat the drive as FAT32 and copy the music back.",
        _ => "The M-918DAB only reads FAT16 and FAT32.",
    };

    public static string ReadingFiles(int count) => $"{Reading} {Files(count)}";

    public static string Order(ScannedFolder contents, SortEnd? sortEnd)
    {
        var order = contents.HasLeftovers ? Interrupted : Order(contents);
        return sortEnd switch
        {
            null => order,
            SortEnd.Finished => $"Done. {order}",
            SortEnd.Stopped => $"Stopped. {order}",
            SortEnd.Failed when contents.HasLeftovers => $"{SortFailed} There are still staging folders of an earlier sort.",
            SortEnd.Failed => $"{SortFailed} {order}",
            _ => throw new NotSupportedException($"Unsupported end of a sort: {sortEnd}"),
        };
    }

    public static string Sorting(double fraction) => $"Sorting... {fraction:P0} · Don't unplug the drive.";

    public static string WingetNotStarted(string reason) => $"winget, the package manager of Windows, couldn't be started: {reason}. It's part of the App Installer from the Microsoft Store.";

    public static string Found(int count) => $"{Searching} {count:N0} found";

    public static string ReadingDetails(int done, int total) => $"Reading {done:N0} / {Files(total)}...";

    public static string Added(int added, int alreadyListed, int skipped)
    {
        List<string> parts = [added > 0 ? $"Added {Files(added)}." : "No new audio files."];
        if (alreadyListed > 0)
            parts.Add($"{Files(alreadyListed)} already in the list.");
        if (skipped > 0)
            parts.Add($"Skipped {Files(skipped)} without audio or that can't be read.");

        return string.Join(" ", parts);
    }

    public static string Plan(int fileCount, int partCount) => (fileCount, partCount) switch
    {
        (1, 0) => "1 file, which isn't longer than a part.",
        (_, 0) => $"{Files(fileCount)}, none of them longer than a part.",
        _ => $"{Files(fileCount)}, {Parts(partCount)}. The parts are saved next to the originals.",
    };

    public static string Splitting(string name, int number, int total) => $"Splitting {name} · {number:N0} / {Files(total)}";

    public static string SplitFinished(int fileCount, int partCount, int failedCount) => (fileCount, failedCount) switch
    {
        (_, 0) => $"Done. {Files(fileCount)} split into {Parts(partCount)}.",
        (0, _) => $"{Files(failedCount)} couldn't be split.",
        _ => $"{Files(fileCount)} split into {Parts(partCount)}. {Files(failedCount)} couldn't be split.",
    };

    public static string SplitStopped(int fileCount) => fileCount > 0 ? $"Stopped after {Files(fileCount)}." : "Stopped before the first file was done.";

    public static string Files(int count) => count == 1 ? "1 file" : $"{count:N0} files";

    private static string Parts(int count) => count == 1 ? "1 part" : $"{count:N0} parts";

    private static string Order(ScannedFolder contents) => (contents.UnorderedCount, contents.FolderCount) switch
    {
        (0, 1) => "The folder is in order.",
        (0, var folders) => $"All {folders:N0} folders are in order.",
        (_, 1) => "The folder is out of order.",
        (1, var folders) => $"1 of {folders:N0} folders is out of order.",
        (var unordered, var folders) => $"{unordered:N0} of {folders:N0} folders are out of order.",
    };
}
