namespace M918DAB_Formatter.Services;

public interface IFolderSorter
{
    /// <summary>
    /// Puts a folder and all its subfolders in name order. Stopping moves the entries of the folder in progress back
    /// into it.
    /// </summary>
    /// <param name="progress">Gets the share of the work that's done, from 0 to 1.</param>
    /// <returns>The number of entries that couldn't be moved.</returns>
    /// <exception cref="OperationCanceledException">The sort was stopped.</exception>
    int Sort(string folderPath, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
