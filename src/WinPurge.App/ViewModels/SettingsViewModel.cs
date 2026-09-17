using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public sealed record ThemeOption(ThemeMode Value, string Label);

public partial class SettingsViewModel : ObservableObject
{
    public IReadOnlyList<ThemeOption> ThemeOptions { get; } = new List<ThemeOption>
    {
        new(ThemeMode.System, "Как в системе"),
        new(ThemeMode.Light, "Светлая"),
        new(ThemeMode.Dark, "Тёмная"),
    };

    [ObservableProperty] private ThemeMode _theme;
    [ObservableProperty] private bool _confirmDestructiveActions;
    [ObservableProperty] private bool _runAtWindowsStartup;

    public string VersionLabel =>
        $"Версия {typeof(SettingsViewModel).Assembly.GetName().Version?.ToString(3) ?? "1.0.0"}";

    public event EventHandler<ThemeMode>? ThemeChanged;

    public SettingsViewModel()
    {
        var settings = AppSettingsProvider.Current;
        _theme = settings.Theme;
        _confirmDestructiveActions = settings.ConfirmDestructiveActions;
        _runAtWindowsStartup = SelfStartupRegistrar.IsRegistered();
    }

    partial void OnThemeChanged(ThemeMode value)
    {
        AppSettingsProvider.Current.Theme = value;
        AppSettingsProvider.Save();
        ThemeChanged?.Invoke(this, value);
    }

    partial void OnConfirmDestructiveActionsChanged(bool value)
    {
        AppSettingsProvider.Current.ConfirmDestructiveActions = value;
        AppSettingsProvider.Save();
    }

    partial void OnRunAtWindowsStartupChanged(bool value)
    {
        SelfStartupRegistrar.SetEnabled(value);
    }
}
