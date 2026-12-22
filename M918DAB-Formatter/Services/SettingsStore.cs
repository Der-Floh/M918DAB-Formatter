using System.Configuration;

using M918DAB_Formatter.Models;
using M918DAB_Formatter.Properties;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Services;

/// <summary>
/// Reads and writes the per-user settings. Settings carry over to new versions, and a corrupt settings file is
/// replaced with the defaults instead of keeping the app from starting.
/// </summary>
internal sealed class SettingsStore(Settings settings) : ISettingsStore
{
    private static readonly string SectionName = "userSettings/" + typeof(Settings).FullName;

    private readonly Settings _settings = settings ?? throw new ArgumentNullException(nameof(settings));

    public UserSettings Load()
    {
        DeleteUnreadableFile();
        UpgradeOnce();
        return new UserSettings(
            sortFolder: _settings.LastSortFolderPath ?? string.Empty,
            audioFolder: _settings.LastSplitterFolderPath ?? string.Empty,
            partMinutes: Math.Max(UserSettings.MinPartMinutes, Math.Min(UserSettings.MaxPartMinutes, _settings.PartMinutes)));
    }

    public void Save(UserSettings settings)
    {
        if (settings is null)
            throw new ArgumentNullException(nameof(settings));

        _settings.LastSortFolderPath = settings.SortFolder;
        _settings.LastSplitterFolderPath = settings.AudioFolder;
        _settings.PartMinutes = settings.PartMinutes;
        IgnoreFileErrors(_settings.Save);
    }

    /// <summary>
    /// Has to come before the first access to the settings: once that has failed, every later one fails as well until
    /// the app is restarted, even without the file.
    /// </summary>
    private static void DeleteUnreadableFile()
    {
        try
        {
            var configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);
            var isUnreadable = configuration.HasFile && configuration.GetSection(SectionName) is null;
            if (isUnreadable)
                FileHelper.TryDelete(configuration.FilePath);
        }
        catch (ConfigurationErrorsException ex)
        {
            FileHelper.TryDelete(ex.Filename);
        }
    }

    private void UpgradeOnce()
    {
        if (!_settings.UpgradeRequired)
            return;

        IgnoreFileErrors(_settings.Upgrade);
        _settings.UpgradeRequired = false;
        IgnoreFileErrors(_settings.Save);
    }

    private static void IgnoreFileErrors(Action access)
    {
        try
        {
            access();
        }
        catch (ConfigurationErrorsException)
        {
            // Losing a preference must not interrupt the user's work.
        }
    }
}
