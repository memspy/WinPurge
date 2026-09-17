namespace WinPurge.Core.Settings;

public static class AppSettingsProvider
{
    private static readonly SettingsService Service = new();

    public static AppSettings Current { get; } = Service.Load();

    public static void Save() => Service.Save(Current);
}
