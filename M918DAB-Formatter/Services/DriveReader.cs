using M918DAB_Formatter.Models;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Services;

public sealed class DriveReader : IDriveReader
{
    public DriveDetails ReadDrive(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            throw new ArgumentException("The folder path must not be empty.", nameof(folderPath));

        var root = Path.GetPathRoot(Path.GetFullPath(folderPath));
        try
        {
            var drive = new DriveInfo(root);
            return new DriveDetails(
                Name: $"{LabelOf(drive)} ({drive.Name.TrimEnd(Path.DirectorySeparatorChar)})",
                Format: FatDirectory.GetVolumeFormat(root),
                Size: drive.TotalSize,
                IsRemovable: IsRemovable(drive),
                IsReadable: FatDirectory.IsDeviceReadable(root));
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            return new DriveDetails(root, Format: null, Size: 0, IsRemovable: false, IsReadable: false);
        }
    }

    public ScannedFolder ReadFolder(string folderPath, IProgress<int>? progress = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            throw new ArgumentException("The folder path must not be empty.", nameof(folderPath));

        var fileCount = 0;
        return Read(Path.GetFullPath(folderPath));

        ScannedFolder Read(string path)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!FatDirectory.TryRead(path, out var entries))
                throw new IOException($"The folder {path} couldn't be read.");

            fileCount += entries.Count(entry => !entry.IsDirectory);
            progress?.Report(fileCount);
            return new ScannedFolder(path, [.. entries.Select(entry => ToScannedEntry(path, entry))], SortFileHelper.IsInOrder(entries), SortFileHelper.HasLeftovers(entries));
        }

        ScannedEntry ToScannedEntry(string parent, FatDirectoryEntry entry)
        {
            var isRead = entry.IsDirectory && !SortFileHelper.IsSkipped(entry);
            return new ScannedEntry(entry.Name, entry.IsDirectory, isRead ? Read(Path.Combine(parent, entry.Name)) : null);
        }
    }

    private static string LabelOf(DriveInfo drive)
    {
        if (drive.VolumeLabel is { Length: > 0 } label)
            return label;

        return IsRemovable(drive) ? "USB drive" : "Drive";
    }

    private static bool IsRemovable(DriveInfo drive) => drive.DriveType == DriveType.Removable;
}
