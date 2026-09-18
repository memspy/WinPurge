using WinPurge.Core.Localization;

namespace WinPurge.Core.Settings;

public enum ThemeMode { System, Light, Dark }

public sealed class AppSettings
{
    public ThemeMode Theme { get; set; } = ThemeMode.System;
    public bool ConfirmDestructiveActions { get; set; } = true;
    public AppLanguage? Language { get; set; }
}
