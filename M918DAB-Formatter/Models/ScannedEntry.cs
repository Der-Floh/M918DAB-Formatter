namespace M918DAB_Formatter.Models;

/// <param name="Contents">What's in the folder, or <see langword="null"/> for files and for system folders, which aren't read.</param>
public sealed record ScannedEntry(string Name, bool IsFolder, ScannedFolder? Contents);
