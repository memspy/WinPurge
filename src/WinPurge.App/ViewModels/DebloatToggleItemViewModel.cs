using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Debloat;
using WinPurge.Core.Localization;

namespace WinPurge.App.ViewModels;

public partial class DebloatToggleItemViewModel : ObservableObject
{
    public IDebloatAction Action { get; }

    [ObservableProperty] private bool _isOn;
    [ObservableProperty] private bool _isBusy;

    public string Name => Action.Name;
    public string Description => Action.Description;

    public DebloatToggleItemViewModel(IDebloatAction action)
    {
        Action = action;
        LocalizationManager.LanguageChanged += () => OnPropertyChanged((string?)null);
    }

    public async Task RefreshAsync()
    {
        IsBusy = true;
        try { IsOn = await Action.IsAppliedAsync(); }
        finally { IsBusy = false; }
    }

    partial void OnIsOnChanged(bool value)
    {
        if (IsBusy) return;
        _ = ApplyChangeAsync(value);
    }

    private async Task ApplyChangeAsync(bool value)
    {
        IsBusy = true;
        try
        {
            if (value) await Action.ApplyAsync();
            else await Action.RevertAsync();
        }
        finally { IsBusy = false; }
    }
}
