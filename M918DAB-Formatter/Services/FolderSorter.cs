using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Services;

public sealed class FolderSorter : IFolderSorter
{
    public int Sort(string folderPath, IProgress<double>? progress = null, CancellationToken cancellationToken = default) =>
        SortFileHelper.SortFiles(folderPath, (fraction, _) => progress?.Report(fraction), cancellationToken);
}
