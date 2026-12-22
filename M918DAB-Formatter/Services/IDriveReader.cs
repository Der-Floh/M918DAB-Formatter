using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public interface IDriveReader
{
    /// <returns>The drive that <paramref name="folderPath"/> is on.</returns>
    DriveDetails ReadDrive(string folderPath);

    /// <summary>Reads a folder on a FAT drive with all its subfolders and checks their order.</summary>
    /// <param name="progress">Gets the number of files found so far, after each folder.</param>
    /// <exception cref="IOException">A folder couldn't be read.</exception>
    /// <exception cref="OperationCanceledException">Reading was stopped.</exception>
    ScannedFolder ReadFolder(string folderPath, IProgress<int>? progress = null, CancellationToken cancellationToken = default);
}
