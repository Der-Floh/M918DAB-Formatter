using System.Security;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.ViewModels;

internal static class FolderTree
{
    public static FolderNode Of(ScannedFolder folder, string name, NodeKind kind, ISet<string> expandedFolders) =>
        new(name, folder.FullPath, kind, () => [.. folder.Entries.Select(entry => ToNode(folder, entry, expandedFolders))])
        {
            IsOutOfOrder = !folder.IsInOrder,
            HasUnorderedInside = folder.UnorderedCount > (folder.IsInOrder ? 0 : 1),
            IsExpanded = expandedFolders.Contains(folder.FullPath),
        };

    /// <summary>Reads each folder when its row appears. That suits drives of any size, but doesn't tell what's out of order.</summary>
    public static FolderNode OnDisk(DirectoryInfo folder, string name, NodeKind kind, ISet<string> expandedFolders) =>
        new(name, folder.FullName, kind, () => [.. Read(folder).Select(entry => ToNode(entry, expandedFolders))])
        {
            IsExpanded = expandedFolders.Contains(folder.FullName),
        };

    private static FolderNode ToNode(ScannedFolder parent, ScannedEntry entry, ISet<string> expandedFolders) => entry.Contents is { } contents
        ? Of(contents, entry.Name, NodeKind.Folder, expandedFolders)
        : Leaf(entry.Name, Path.Combine(parent.FullPath, entry.Name), entry.IsFolder ? NodeKind.Folder : KindOfFile(entry.Name));

    private static FolderNode ToNode(FileSystemInfo entry, ISet<string> expandedFolders) => entry is DirectoryInfo folder
        ? OnDisk(folder, folder.Name, NodeKind.Folder, expandedFolders)
        : Leaf(entry.Name, entry.FullName, KindOfFile(entry.Name));

    private static FolderNode Leaf(string name, string fullPath, NodeKind kind) => new(name, fullPath, kind, () => []);

    private static NodeKind KindOfFile(string name) => AudioFormats.IsAudio(name) ? NodeKind.Music : NodeKind.File;

    private static IReadOnlyList<FileSystemInfo> Read(DirectoryInfo folder)
    {
        try
        {
            return [.. FATHelper.EnumerateInKenwoodOrder(folder)];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            return [];
        }
    }
}
