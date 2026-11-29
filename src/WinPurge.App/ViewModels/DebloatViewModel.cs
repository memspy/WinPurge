using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.App.Services;
using WinPurge.Core.Debloat;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public partial class DebloatViewModel : PageViewModelBase
{
    private sealed record CheckResult(Dictionary<IDebloatAction, bool> States, bool PackagesKnown);

    private bool _hasChecked;

    public ObservableCollection<DebloatAppItemViewModel> Apps { get; }
    public IReadOnlyList<TweakSectionViewModel> Sections { get; }

    protected override string TitleKey => "nav.debloat";

    public string CheckButtonLabel => T("debloat.button.check");
    public string RemoveAppsButtonLabel => T("debloat.button.remove-apps");
    public string AppsSectionLabel => T("debloat.section.apps");

    public DebloatViewModel()
    {
        StatusMessage = T("debloat.status.default");

        Apps = new ObservableCollection<DebloatAppItemViewModel>(
            BloatwareCatalog.All.Select(a => new DebloatAppItemViewModel(a)));

        var toggleActions = TweakCatalog.All
            .Concat(TelemetryTaskCatalog.All)
            .Concat(ServiceCatalog.All)
            .ToList();

        Sections = new List<TweakSectionViewModel>
        {
            BuildSection("debloat.section.privacy", DebloatCategory.Privacy, toggleActions),
            BuildSection("debloat.section.explorer", DebloatCategory.Explorer, toggleActions),
            BuildSection("debloat.section.taskbar", DebloatCategory.Taskbar, toggleActions),
            BuildSection("debloat.section.start-menu", DebloatCategory.StartMenu, toggleActions),
            BuildSection("debloat.section.system", DebloatCategory.System, toggleActions),
        };
    }

    private static TweakSectionViewModel BuildSection(
        string titleKey, DebloatCategory category, IEnumerable<IDebloatAction> actions) =>
        new(titleKey, actions.Where(a => a.Category == category).Select(a => new DebloatToggleItemViewModel(a)));

    protected override void OnLocalizationChanged()
    {
        foreach (var app in Apps) app.RefreshLocalization();
        foreach (var section in Sections) section.RefreshLocalization();
        base.OnLocalizationChanged();
    }

    public Task EnsureCheckedAsync() => _hasChecked ? Task.CompletedTask : CheckAsync();

    [RelayCommand]
    private async Task CheckAsync()
    {
        if (IsBusy) return;
        BeginBusy(T("debloat.status.checking"), indeterminate: true);

        try
        {
            var actions = Apps.Select(a => a.Action)
                .Concat(Sections.SelectMany(s => s.Items).Select(i => i.Action))
                .ToList();

            var result = await Task.Run(() => EvaluateAsync(actions));
            ApplyResult(result);
            _hasChecked = true;
        }
        catch (Exception ex)
        {
            StatusMessage = T("common.status.error", ex.Message);
        }
        finally
        {
            EndBusy();
        }
    }

    private static async Task<CheckResult> EvaluateAsync(IReadOnlyList<IDebloatAction> actions)
    {
        var snapshot = await SystemSnapshot.CaptureAsync();
        var states = new Dictionary<IDebloatAction, bool>(actions.Count);

        foreach (var action in actions)
        {
            try { states[action] = action.IsApplied(snapshot); }
            catch { states[action] = false; }
        }

        return new CheckResult(states, snapshot.PackagesKnown);
    }

    private void ApplyResult(CheckResult result)
    {
        if (result.PackagesKnown)
        {
            foreach (var app in Apps)
                app.SetState(installed: !result.States[app.Action]);
        }

        var active = 0;
        foreach (var item in Sections.SelectMany(s => s.Items))
        {
            var isOn = result.States[item.Action];
            item.SetState(isOn);
            if (isOn) active++;
        }

        var installed = Apps.Count(a => a.IsPresent);
        StatusMessage = T("debloat.status.summary", installed, active);
    }

    [RelayCommand]
    private async Task RemoveSelectedAppsAsync()
    {
        if (IsBusy) return;

        var toRemove = Apps.Where(a => a.IsSelected && a.IsInstalled).ToList();
        if (toRemove.Count == 0) return;

        if (AppSettingsProvider.Current.ConfirmDestructiveActions)
        {
            var confirmed = await ConfirmationDialog.ShowAsync(
                T("debloat.confirm.title"),
                T("debloat.confirm.message", toRemove.Count));
            if (!confirmed) return;
        }

        BeginBusy(string.Empty);
        var done = 0;

        try
        {
            foreach (var app in toRemove)
            {
                StatusMessage = T("debloat.status.removing", app.Name);
                try { await app.RemoveAsync(); }
                catch (Exception ex) { StatusMessage = T("common.status.error", ex.Message); }
                Progress = (double)(++done) / toRemove.Count;
            }

            StatusMessage = T("debloat.status.done");
        }
        finally
        {
            EndBusy();
        }
    }
}
