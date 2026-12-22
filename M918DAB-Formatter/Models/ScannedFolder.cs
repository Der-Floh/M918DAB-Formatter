namespace M918DAB_Formatter.Models;

/// <summary>A folder on a FAT drive with everything below it, in the order the M-918DAB plays it.</summary>
public sealed class ScannedFolder
{
    public ScannedFolder(string fullPath, IReadOnlyList<ScannedEntry> entries, bool isInOrder, bool hasLeftovers)
    {
        if (entries is null)
            throw new ArgumentNullException(nameof(entries));

        FullPath = fullPath;
        Entries = entries;
        IsInOrder = isInOrder;

        var subfolders = entries.Select(entry => entry.Contents).OfType<ScannedFolder>().ToList();
        FolderCount = 1 + subfolders.Sum(folder => folder.FolderCount);
        FileCount = entries.Count(entry => !entry.IsFolder) + subfolders.Sum(folder => folder.FileCount);
        UnorderedCount = (isInOrder ? 0 : 1) + subfolders.Sum(folder => folder.UnorderedCount);
        HasLeftovers = hasLeftovers || subfolders.Any(folder => folder.HasLeftovers);
    }

    public string FullPath { get; }

    public IReadOnlyList<ScannedEntry> Entries { get; }

    public bool IsInOrder { get; }

    /// <summary>The number of folders, including this one.</summary>
    public int FolderCount { get; }

    public int FileCount { get; }

    /// <summary>The number of folders that are out of order, including this one.</summary>
    public int UnorderedCount { get; }

    /// <summary>Whether an interrupted sort left something behind in this folder or one below it.</summary>
    public bool HasLeftovers { get; }

    public override string ToString() => $"{FullPath}: {UnorderedCount} of {FolderCount} folders out of order";
}
