using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using ThemeMode = WinPurge.Core.Settings.ThemeMode;

namespace WinPurge.App.Services;

public static class ThemeController
{
    private static readonly Color AccentColor = Color.FromRgb(0x00, 0x78, 0xD4);

    public static void Apply(ThemeMode mode)
    {
        var window = Application.Current?.MainWindow;

        if (mode == ThemeMode.System)
        {
            ApplicationThemeManager.ApplySystemTheme(false);
            if (window != null)
            {
                if (window.IsLoaded) SystemThemeWatcher.Watch(window, WindowBackdropType.Mica, false);
                else window.Loaded += (_, _) => SystemThemeWatcher.Watch(window, WindowBackdropType.Mica, false);
            }

        }
        else
        {
            if (window != null && window.IsLoaded) SystemThemeWatcher.UnWatch(window);
            var theme = mode == ThemeMode.Dark ? ApplicationTheme.Dark : ApplicationTheme.Light;
            ApplicationThemeManager.Apply(theme, WindowBackdropType.Mica, false);
        }

        ApplicationAccentColorManager.Apply(AccentColor, ApplicationThemeManager.GetAppTheme());
    }
}
