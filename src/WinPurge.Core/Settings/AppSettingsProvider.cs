using WinPurge.Core.Localization;

namespace WinPurge.Core.Settings;

public static class AppSettingsProvider
{
    private static readonly SettingsService Service = new();

    public static AppSettings Current { get; }

    static AppSettingsProvider()
    {
        Current = Service.Load();

        var language = Current.Language ?? LocalizationManager.DetectSystemLanguage();
        Current.Language = language;
        LocalizationManager.SetLanguage(language);

        Service.Save(Current);
    }

    public static void Save() => Service.Save(Current);
}
