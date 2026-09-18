using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Debloat;
using WinPurge.Core.Localization;

namespace WinPurge.App.ViewModels;

public partial class DebloatAppItemViewModel : ObservableObject
{
    public IDebloatAction Action { get; }

    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private bool _isInstalled = true;
    [ObservableProperty] private bool _isBusy;

    public string Name => Action.Name;
    public string RemovedLabel => LocalizationManager.T("debloat.app.removed");

    public DebloatAppItemViewModel(IDebloatAction action)
    {
        Action = action;
        IsSelected = action.RecommendedByDefault;
        LocalizationManager.LanguageChanged += () => OnPropertyChanged((string?)null);
    }

    public async Task RefreshAsync()
    {
        IsBusy = true;
        try { IsInstalled = !await Action.IsAppliedAsync(); }
        finally { IsBusy = false; }
    }

    public async Task RemoveAsync()
    {
        IsBusy = true;
        try
        {
            await Action.ApplyAsync();
            IsInstalled = false;
        }
        finally { IsBusy = false; }
    }
}
