using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Models;

/// <param name="Format">The file system, or <see langword="null"/> if Windows doesn't tell.</param>
/// <param name="IsReadable">Whether the M-918DAB can read the drive.</param>
public sealed record DriveDetails(string Name, string? Format, long Size, bool IsRemovable, bool IsReadable)
{
    public string Description => Format is null ? "Unknown file system" : $"{Format} · {ByteSize.Format(Size)}";
}
