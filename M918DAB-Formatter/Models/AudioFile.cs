namespace M918DAB_Formatter.Models;

/// <summary>An audio file in the list.</summary>
/// <param name="relativePath">
/// The file's path relative to the parent of the folder it was added with, or just its name when it was added on its own.
/// </param>
public sealed class AudioFile(string fullPath, string relativePath)
{
    public string FullPath { get; } = fullPath;

    public string RelativePath { get; } = relativePath;

    public override string ToString() => FullPath;
}
