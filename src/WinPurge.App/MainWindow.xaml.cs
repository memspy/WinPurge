using Wpf.Ui.Controls;
using WinPurge.App.Services;
using WinPurge.App.ViewModels;
using WinPurge.App.Views;
using WinPurge.Core.Localization;

namespace WinPurge.App;

public partial class MainWindow : FluentWindow
{
    public MainWindow()
    {
        var settingsViewModel = new SettingsViewModel();
        settingsViewModel.ThemeChanged += (_, theme) => ThemeController.Apply(theme);
        ThemeController.Apply(settingsViewModel.Theme);

        InitializeComponent();

        var pages = new ViewProvider()
            .Add(typeof(CleanupView), new CleanupView(new CleanupViewModel()))
            .Add(typeof(DebloatView), new DebloatView(new DebloatViewModel()))
            .Add(typeof(StartupView), new StartupView(new StartupViewModel()))
            .Add(typeof(SettingsView), new SettingsView(settingsViewModel));
        RootNavigation.SetPageProviderService(pages);

        RefreshNavLabels();
        LocalizationManager.LanguageChanged += RefreshNavLabels;

        Loaded += (_, _) => RootNavigation.Navigate(typeof(CleanupView));
    }

    private void RefreshNavLabels()
    {
        NavCleanup.Content = LocalizationManager.T("nav.cleanup");
        NavDebloat.Content = LocalizationManager.T("nav.debloat");
        NavStartup.Content = LocalizationManager.T("nav.startup");
        NavSettings.Content = LocalizationManager.T("nav.settings");
    }
}
