using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public interface ISettingsStore
{
    UserSettings Load();

    void Save(UserSettings settings);
}
