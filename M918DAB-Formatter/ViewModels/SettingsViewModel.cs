using System.Runtime.CompilerServices;

using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    public SettingsViewModel(UserSettings settings)
    {
        if (settings is null)
            throw new ArgumentNullException(nameof(settings));

        SortFolder = settings.SortFolder;
        AudioFolder = settings.AudioFolder;
        PartMinutes = settings.PartMinutes;
    }

    public event Action? Changed;

    public string SortFolder { get; set => ChangeSetting(ref field, value); }

    public string AudioFolder { get; set => ChangeSetting(ref field, value); }

    public double PartMinutes { get; set => ChangeSetting(ref field, value); }

    public UserSettings ToUserSettings() => new(SortFolder, AudioFolder, PartMinutes);

    private void ChangeSetting<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
    {
        if (Set(ref field, value, propertyName))
            Changed?.Invoke();
    }
}
