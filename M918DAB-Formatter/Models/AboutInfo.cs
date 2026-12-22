namespace M918DAB_Formatter.Models;

public sealed class AboutInfo(string appVersion, string licenseText)
{
    public string AppVersion { get; } = appVersion;

    public string LicenseText { get; } = licenseText;

    public override string ToString() => $"M-918DAB Formatter {AppVersion}";
}
