using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Debloat;

namespace WinPurge.App.ViewModels;

public partial class DebloatToggleItemViewModel : ObservableObject
{
    private bool _suppressApply;

    public IDebloatAction Action { get; }

    [ObservableProperty] private bool _isOn;
    [ObservableProperty] private bool _isBusy;

    public string Name => Action.Name;
    public string Description => Action.Description;

    public DebloatToggleItemViewModel(IDebloatAction action)
    {
        Action = action;
    }

    public void RefreshLocalization() => OnPropertyChanged((string?)null);

    public void SetState(bool isOn) => SetSilently(isOn);

    private void SetSilently(bool isOn)
    {
        _suppressApply = true;
        try { IsOn = isOn; }
        finally { _suppressApply = false; }
    }

    partial void OnIsOnChanged(bool value)
    {
        if (_suppressApply) return;
        _ = ApplyChangeAsync(value);
    }

    private async Task ApplyChangeAsync(bool value)
    {
        IsBusy = true;
        try
        {
            await Task.Run(() => value ? Action.ApplyAsync() : Action.RevertAsync());
        }
        catch
        {
            SetSilently(!value);
        }
        finally { IsBusy = false; }
    }
}
