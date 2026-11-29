using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.Core.Localization;
using WinPurge.Core.Startup;

namespace WinPurge.App.ViewModels;

public partial class StartupItemViewModel : ObservableObject
{
    private readonly StartupManager _manager;
    private bool _suppressApply;

    public StartupItem Item { get; }

    [ObservableProperty] private bool _isOn;
    [ObservableProperty] private bool _isBusy;

    public string Name => Item.Name;
    public string Command => Item.Command;

    public string SourceLabel => Item.Source switch
    {
        StartupSource.RegistryRun => LocalizationManager.T("startup.source.registry"),
        _ => LocalizationManager.T("startup.source.folder")
    };

    public string ScopeLabel => Item.Scope == StartupScope.CurrentUser
        ? LocalizationManager.T("startup.scope.current-user")
        : LocalizationManager.T("startup.scope.all-users");

    public string RemoveButtonLabel => LocalizationManager.T("startup.button.remove");

    public event EventHandler? Removed;

    public StartupItemViewModel(StartupItem item, StartupManager manager)
    {
        Item = item;
        _manager = manager;
        _isOn = item.IsEnabled;
    }

    public void RefreshLocalization() => OnPropertyChanged((string?)null);

    partial void OnIsOnChanged(bool value)
    {
        if (_suppressApply) return;
        _ = ToggleAsync(value);
    }

    private async Task ToggleAsync(bool value)
    {
        IsBusy = true;
        try
        {
            await Task.Run(() => value ? _manager.EnableAsync(Item) : _manager.DisableAsync(Item));
        }
        catch
        {
            _suppressApply = true;
            try { IsOn = !value; }
            finally { _suppressApply = false; }
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task RemoveAsync()
    {
        IsBusy = true;
        try
        {
            await Task.Run(() => _manager.RemoveAsync(Item));
            Removed?.Invoke(this, EventArgs.Empty);
        }
        catch { }
        finally { IsBusy = false; }
    }
}
