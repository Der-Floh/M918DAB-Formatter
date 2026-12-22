using System.Windows;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Utils;
using M918DAB_Formatter.ViewModels;

namespace M918DAB_Formatter.Views;

internal sealed class Dialogs(Window owner) : IDialogs
{
    private const string FfmpegDownloadUrl = "https://ffmpeg.org/download.html#build-windows";

    private static readonly string ParagraphBreak = Environment.NewLine + Environment.NewLine;
    private static readonly string AudioPatterns = string.Join(";", AudioFormats.Extensions.Select(extension => "*" + extension));
    private static readonly string AudioFileFilter = $"Audio files ({AudioPatterns.Replace(";", "; ")})|{AudioPatterns}|All files (*.*)|*.*";

    public string? SelectFolderToSort(string initialFolder) => IOHelper.SelectFolder(owner, "Select the USB drive or folder to sort (subfolders included)", initialFolder);

    public IReadOnlyList<string> SelectAudioFiles(string initialFolder) => IOHelper.SelectFiles(owner, "Add audio files", AudioFileFilter, initialFolder);

    public string? SelectAudioFolder(string initialFolder) => IOHelper.SelectFolder(owner, "Add a folder with audio files (subfolders included)", initialFolder);

    public void ShowAbout(AboutInfo aboutInfo) => new AboutWindow(aboutInfo) { Owner = owner }.ShowDialog();

    public void ShowSortError(string message) => MessageDialog.Show(owner, new Message(MessageKind.Error, "The sort didn't finish", message));

    public void WarnAboutUnsortedFolders(int unorderedCount, int unmovedCount)
    {
        var folders = unorderedCount == 1 ? "1 folder is" : $"{unorderedCount:N0} folders are";
        var entries = unmovedCount == 1 ? "1 entry" : $"{unmovedCount:N0} entries";
        var reason = unmovedCount > 0
            ? $" {entries} couldn't be moved, usually because another program has them open. Close it and sort again."
            : " Sort again, and make sure no other program uses the drive.";
        MessageDialog.Show(owner, new Message(MessageKind.Warning, "Not everything is in order", $"{folders} still out of order.{reason}"));
    }

    public void WarnAboutFailedSplits(int failedCount) => MessageDialog.Show(owner, new Message(
        MessageKind.Warning,
        "Finished with errors",
        $"{StatusTexts.Files(failedCount)} couldn't be split. The Status column shows why."));

    public void OpenFfmpegDownload() => IOHelper.OpenUrl(FfmpegDownloadUrl);

    public void ShowInstallError(string reason) => MessageDialog.Show(owner, new Message(
        MessageKind.Error,
        "FFmpeg couldn't be installed",
        string.Join(ParagraphBreak, reason, "Click Download to get FFmpeg from its website instead.")));

    public bool ConfirmStopAndClose(bool isSorting, bool isSplitting, bool isInstalling)
    {
        List<string> paragraphs = [];
        if (isSorting)
            paragraphs.Add("A sort is still running. If you stop now, everything in the folder it's working on is moved back into place, but the drive stays only partly sorted until you sort it again.");
        if (isSplitting)
            paragraphs.Add("A split is still running. If you stop now, the file it's working on isn't split. The parts of finished files stay.");
        if (isInstalling)
            paragraphs.Add("FFmpeg is still being installed. If you stop now, you'll have to start the installation again.");

        return MessageDialog.Ask(owner, new Message(
            MessageKind.Warning,
            "Still working",
            string.Join(ParagraphBreak, paragraphs),
            AcceptText: "Stop and close",
            DeclineText: "Keep running",
            IsDeclineDefault: true));
    }
}
