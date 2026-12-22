namespace M918DAB_Formatter.Utils;

public static class AudioFormats
{
    public static IReadOnlyList<string> Extensions { get; } = [".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma"];

    public static bool IsAudio(string fileName) => Extensions.Contains(Path.GetExtension(fileName), StringComparer.OrdinalIgnoreCase);
}
