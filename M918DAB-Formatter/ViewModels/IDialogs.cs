using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.ViewModels;

public interface IDialogs
{
    string? SelectFolderToSort(string initialFolder);

    IReadOnlyList<string> SelectAudioFiles(string initialFolder);

    string? SelectAudioFolder(string initialFolder);

    void ShowAbout(AboutInfo aboutInfo);

    void ShowSortError(string message);

    void WarnAboutUnsortedFolders(int unorderedCount, int unmovedCount);

    void WarnAboutFailedSplits(int failedCount);

    void OpenFfmpegDownload();

    void ShowInstallError(string reason);

    bool ConfirmStopAndClose(bool isSorting, bool isSplitting, bool isInstalling);
}
