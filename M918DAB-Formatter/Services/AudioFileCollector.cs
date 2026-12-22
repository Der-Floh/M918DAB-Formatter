using System.Security;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Services;

public sealed class AudioFileCollector : IAudioFileCollector
{
    private static readonly char[] PathSeparators = [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar];
    private static readonly IComparer<AudioFile> NaturalPathOrder = Comparer<AudioFile>.Create((a, b) => NaturalFileNameComparer.Instance.Compare(a.FullPath, b.FullPath));

    public CollectedFiles Collect(IEnumerable<string> paths, IProgress<int>? progress = null, CancellationToken cancellationToken = default)
    {
        if (paths is null)
            throw new ArgumentNullException(nameof(paths));

        List<AudioFile> files = [];
        var skipped = 0;
        foreach (var path in paths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Directory.Exists(path))
            {
                skipped += CollectFolder(Path.GetFullPath(path), files, progress, cancellationToken);
            }
            else if (File.Exists(path))
            {
                files.Add(new AudioFile(Path.GetFullPath(path), Path.GetFileName(path)));
                progress?.Report(files.Count);
            }
            else
            {
                skipped++;
            }
        }

        return new CollectedFiles(files, skipped);
    }

    /// <summary>
    /// Adds every audio file below <paramref name="folder"/>, without following junctions or symbolic links.
    /// </summary>
    /// <returns>The number of subfolders that couldn't be read.</returns>
    private static int CollectFolder(string folder, List<AudioFile> files, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var relativeBase = RelativeBaseOf(folder);
        var firstFound = files.Count;
        var unreadable = 0;
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new DirectoryInfo(folder));
        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var directory = pending.Pop();
            try
            {
                foreach (var entry in directory.EnumerateFileSystemInfos())
                {
                    if (entry is DirectoryInfo subdirectory && (subdirectory.Attributes & FileAttributes.ReparsePoint) == 0)
                    {
                        pending.Push(subdirectory);
                    }
                    else if (entry is FileInfo file && AudioFormats.IsAudio(file.Name))
                    {
                        files.Add(new AudioFile(file.FullName, file.FullName.Substring(relativeBase.Length)));
                        progress?.Report(files.Count);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
            {
                unreadable++;
            }
        }

        files.Sort(firstFound, files.Count - firstFound, NaturalPathOrder);
        return unreadable;
    }

    /// <summary>
    /// The parent of <paramref name="folder"/>, so the list shows the folder's own name in front of its files. A drive
    /// root has no parent and is its own base.
    /// </summary>
    private static string RelativeBaseOf(string folder)
    {
        var parent = Path.GetDirectoryName(folder.TrimEnd(PathSeparators)) ?? folder;
        return parent.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
            ? parent
            : parent + Path.DirectorySeparatorChar;
    }
}
