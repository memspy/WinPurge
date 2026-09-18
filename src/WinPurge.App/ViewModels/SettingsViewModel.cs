using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Localization;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public sealed record ThemeOption(ThemeMode Value, string Label);
public sealed record LanguageOption(AppLanguage Value, string Label);

public partial class SettingsViewModel : ObservableObject
{
    public IReadOnlyList<LanguageOption> LanguageOptions { get; } = new List<LanguageOption>
    {
        new(AppLanguage.English, "English"),
        new(AppLanguage.Russian, "Русский"),
        new(AppLanguage.Chinese, "中文"),
        new(AppLanguage.Spanish, "Español"),
        new(AppLanguage.French, "Français"),
        new(AppLanguage.German, "Deutsch"),
    };

    public IReadOnlyList<ThemeOption> ThemeOptions => new List<ThemeOption>
    {
        new(ThemeMode.System, LocalizationManager.T("settings.theme.system")),
        new(ThemeMode.Light, LocalizationManager.T("settings.theme.light")),
        new(ThemeMode.Dark, LocalizationManager.T("settings.theme.dark")),
    };

    [ObservableProperty] private ThemeMode _theme;
    [ObservableProperty] private bool _confirmDestructiveActions;
    [ObservableProperty] private bool _runAtWindowsStartup;
    [ObservableProperty] private AppLanguage _language;

    public string VersionLabel =>
        string.Format(LocalizationManager.T("settings.version"), typeof(SettingsViewModel).Assembly.GetName().Version?.ToString(3) ?? "1.0.0");

    public string AppearanceSectionLabel => LocalizationManager.T("settings.section.appearance");
    public string BehaviorSectionLabel => LocalizationManager.T("settings.section.behavior");
    public string AboutSectionLabel => LocalizationManager.T("settings.section.about");
    public string ThemeHeaderLabel => LocalizationManager.T("settings.theme.header");
    public string ThemeDescriptionLabel => LocalizationManager.T("settings.theme.description");
    public string ConfirmHeaderLabel => LocalizationManager.T("settings.confirm.header");
    public string ConfirmDescriptionLabel => LocalizationManager.T("settings.confirm.description");
    public string StartupHeaderLabel => LocalizationManager.T("settings.startup.header");
    public string StartupDescriptionLabel => LocalizationManager.T("settings.startup.description");
    public string LanguageHeaderLabel => LocalizationManager.T("settings.language.header");
    public string LanguageDescriptionLabel => LocalizationManager.T("settings.language.description");

    public event EventHandler<ThemeMode>? ThemeChanged;

    public SettingsViewModel()
    {
        var settings = AppSettingsProvider.Current;
        _theme = settings.Theme;
        _confirmDestructiveActions = settings.ConfirmDestructiveActions;
        _runAtWindowsStartup = SelfStartupRegistrar.IsRegistered();
        _language = LocalizationManager.Current;

        LocalizationManager.LanguageChanged += () => OnPropertyChanged((string?)null);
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

    partial void OnLanguageChanged(AppLanguage value)
    {
        AppSettingsProvider.Current.Language = value;
        AppSettingsProvider.Save();
        LocalizationManager.SetLanguage(value);
    }
}
