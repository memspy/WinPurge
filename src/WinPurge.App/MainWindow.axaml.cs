using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using FluentAvalonia.UI.Controls;
using WinPurge.App.ViewModels;
using WinPurge.App.Views;
using WinPurge.Core.Localization;
using WinPurge.Core.Settings;

namespace WinPurge.App;

public partial class MainWindow : Window
{
    private readonly DebloatViewModel _debloatViewModel = new();
    private readonly CleanupView _cleanupView = new() { DataContext = new CleanupViewModel() };
    private readonly DebloatView _debloatView;
    private readonly StartupView _startupView = new() { DataContext = new StartupViewModel() };
    private readonly SettingsView _settingsView;

    public MainWindow()
    {
        InitializeComponent();

        var settingsViewModel = new SettingsViewModel();
        settingsViewModel.ThemeChanged += (_, theme) => ApplyTheme(theme);
        ApplyTheme(settingsViewModel.Theme);
        _settingsView = new SettingsView { DataContext = settingsViewModel };
        _debloatView = new DebloatView { DataContext = _debloatViewModel };

        RefreshNavLabels();
        LocalizationManager.LanguageChanged += RefreshNavLabels;

        ContentArea.Content = _cleanupView;
        NavView.SelectedItem = NavCleanup;
    }

    private void RefreshNavLabels()
    {
        NavCleanup.Content = LocalizationManager.T("nav.cleanup");
        NavDebloat.Content = LocalizationManager.T("nav.debloat");
        NavStartup.Content = LocalizationManager.T("nav.startup");
        NavSettings.Content = LocalizationManager.T("nav.settings");
    }

    private static void ApplyTheme(ThemeMode mode)
    {
        if (Application.Current is not { } app) return;
        app.RequestedThemeVariant = mode switch
        {
            ThemeMode.Light => ThemeVariant.Light,
            ThemeMode.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };
    }

    private void OnNavSelectionChanged(object? sender, NavigationViewSelectionChangedEventArgs e)
    {
        var tag = (e.SelectedItem as NavigationViewItem)?.Tag as string;
        if (tag == "debloat") _ = _debloatViewModel.EnsureCheckedAsync();
        ContentArea.Content = tag switch
        {
            "cleanup" => _cleanupView,
            "debloat" => _debloatView,
            "startup" => _startupView,
            "settings" => _settingsView,
            _ => _cleanupView
        };
    }
}
