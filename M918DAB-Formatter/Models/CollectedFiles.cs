namespace M918DAB_Formatter.Models;

public sealed class CollectedFiles(IReadOnlyList<AudioFile> files, int skippedCount)
{
    public IReadOnlyList<AudioFile> Files { get; } = files;

    public int SkippedCount { get; } = skippedCount;

    public override string ToString() => $"{Files.Count} files, {SkippedCount} skipped";
}
