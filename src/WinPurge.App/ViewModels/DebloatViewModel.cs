using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.App.Services;
using WinPurge.Core.Debloat;
using WinPurge.Core.Localization;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public partial class DebloatViewModel : ObservableObject
{
    public ObservableCollection<DebloatAppItemViewModel> Apps { get; }
    public ObservableCollection<DebloatToggleItemViewModel> PrivacyTweaks { get; }
    public ObservableCollection<DebloatToggleItemViewModel> ExplorerTweaks { get; }
    public ObservableCollection<DebloatToggleItemViewModel> TaskbarTweaks { get; }
    public ObservableCollection<DebloatToggleItemViewModel> StartMenuTweaks { get; }
    public ObservableCollection<DebloatToggleItemViewModel> SystemTweaks { get; }

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = LocalizationManager.T("debloat.status.default");
    [ObservableProperty] private double _progress;

    public string CheckButtonLabel => LocalizationManager.T("debloat.button.check");
    public string RemoveAppsButtonLabel => LocalizationManager.T("debloat.button.remove-apps");
    public string AppsSectionLabel => LocalizationManager.T("debloat.section.apps");
    public string PrivacySectionLabel => LocalizationManager.T("debloat.section.privacy");
    public string ExplorerSectionLabel => LocalizationManager.T("debloat.section.explorer");
    public string TaskbarSectionLabel => LocalizationManager.T("debloat.section.taskbar");
    public string StartMenuSectionLabel => LocalizationManager.T("debloat.section.start-menu");
    public string SystemSectionLabel => LocalizationManager.T("debloat.section.system");

    public DebloatViewModel()
    {
        Apps = new ObservableCollection<DebloatAppItemViewModel>(
            BloatwareCatalog.All.Select(a => new DebloatAppItemViewModel(a)));

        PrivacyTweaks = BuildToggleGroup(DebloatCategory.Privacy);
        ExplorerTweaks = BuildToggleGroup(DebloatCategory.Explorer);
        TaskbarTweaks = BuildToggleGroup(DebloatCategory.Taskbar);
        StartMenuTweaks = BuildToggleGroup(DebloatCategory.StartMenu);
        SystemTweaks = BuildToggleGroup(DebloatCategory.System);

        LocalizationManager.LanguageChanged += () => OnPropertyChanged((string?)null);
    }

    private static ObservableCollection<DebloatToggleItemViewModel> BuildToggleGroup(DebloatCategory category) =>
        new(TweakCatalog.All.Concat(TelemetryTaskCatalog.All).Concat(ServiceCatalog.All)
            .Where(a => a.Category == category)
            .Select(a => new DebloatToggleItemViewModel(a)));

    private IEnumerable<ObservableCollection<DebloatToggleItemViewModel>> ToggleGroups =>
        new[] { PrivacyTweaks, ExplorerTweaks, TaskbarTweaks, StartMenuTweaks, SystemTweaks };

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        StatusMessage = LocalizationManager.T("debloat.status.checking");
        Progress = 0;

        var total = Apps.Count + ToggleGroups.Sum(g => g.Count);
        var done = 0;

        foreach (var app in Apps)
        {
            await app.RefreshAsync();
            done++;
            Progress = (double)done / total;
        }

        foreach (var group in ToggleGroups)
        {
            foreach (var item in group)
            {
                await item.RefreshAsync();
                done++;
                Progress = (double)done / total;
            }
        }

        StatusMessage = LocalizationManager.T("debloat.status.done");
        IsBusy = false;
    }

    [RelayCommand]
    private async Task RemoveSelectedAppsAsync()
    {
        var toRemove = Apps.Where(a => a.IsSelected && a.IsInstalled).ToList();
        if (toRemove.Count == 0) return;

        if (AppSettingsProvider.Current.ConfirmDestructiveActions)
        {
            var confirmed = await ConfirmationDialog.ShowAsync(
                LocalizationManager.T("debloat.confirm.title"),
                string.Format(LocalizationManager.T("debloat.confirm.message"), toRemove.Count));
            if (!confirmed) return;
        }

        IsBusy = true;
        Progress = 0;
        var done = 0;

        foreach (var app in toRemove)
        {
            StatusMessage = string.Format(LocalizationManager.T("debloat.status.removing"), app.Name);
            await app.RemoveAsync();
            done++;
            Progress = (double)done / toRemove.Count;
        }

        StatusMessage = LocalizationManager.T("debloat.status.done");
        IsBusy = false;
    }
}
