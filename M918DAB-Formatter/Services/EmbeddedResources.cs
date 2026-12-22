namespace M918DAB_Formatter.Services;

public static class EmbeddedResources
{
    // These names must match the EmbeddedResource LogicalName items in M918DAB-Formatter.csproj.
    public const string AppLicense = "M918DAB_Formatter.LICENSE.txt";
    public const string ThirdPartyNotices = "M918DAB_Formatter.THIRD-PARTY-NOTICES.txt";

    public static string ReadText(string name)
    {
        using var stream = typeof(EmbeddedResources).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The embedded resource '{name}' is missing. Rebuild M918DAB-Formatter.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
