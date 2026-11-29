using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Debloat;
using WinPurge.Core.Localization;

namespace WinPurge.App.ViewModels;

public partial class DebloatAppItemViewModel : ObservableObject
{
    public IDebloatAction Action { get; }

    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private bool _isInstalled = true;
    [ObservableProperty] private bool _isStateKnown;
    [ObservableProperty] private bool _isBusy;

    public string Name => Action.Name;
    public bool IsRemoved => IsStateKnown && !IsInstalled;
    public bool IsPresent => IsStateKnown && IsInstalled;
    public bool CanSelect => !IsRemoved;

    public string StateLabel => IsRemoved
        ? LocalizationManager.T("debloat.app.removed")
        : LocalizationManager.T("debloat.app.installed");

    public DebloatAppItemViewModel(IDebloatAction action)
    {
        Action = action;
        IsSelected = action.RecommendedByDefault;
    }

    public void RefreshLocalization() => OnPropertyChanged((string?)null);

    public void SetState(bool installed)
    {
        IsInstalled = installed;
        IsStateKnown = true;
        if (!installed) IsSelected = false;
    }

    public async Task RemoveAsync()
    {
        IsBusy = true;
        try
        {
            await Task.Run(() => Action.ApplyAsync());
            SetState(installed: false);
        }
        finally { IsBusy = false; }
    }

    partial void OnIsInstalledChanged(bool value) => NotifyStateChanged();
    partial void OnIsStateKnownChanged(bool value) => NotifyStateChanged();

    private void NotifyStateChanged()
    {
        OnPropertyChanged(nameof(IsRemoved));
        OnPropertyChanged(nameof(IsPresent));
        OnPropertyChanged(nameof(CanSelect));
        OnPropertyChanged(nameof(StateLabel));
    }
}
