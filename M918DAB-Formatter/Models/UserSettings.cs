namespace M918DAB_Formatter.Models;

public sealed class UserSettings(string sortFolder, string audioFolder, double partMinutes)
{
    public const double MinPartMinutes = 1;
    public const double MaxPartMinutes = 100;

    public string SortFolder { get; } = sortFolder;

    public string AudioFolder { get; } = audioFolder;

    public double PartMinutes { get; } = partMinutes;

    public override string ToString() => $"Sort: {SortFolder}; audio: {AudioFolder}; part length: {PartMinutes} min";
}
