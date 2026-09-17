using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.Core.Startup;

namespace WinPurge.App.ViewModels;

public partial class StartupItemViewModel : ObservableObject
{
    private readonly StartupManager _manager;

    public StartupItem Item { get; }

    [ObservableProperty] private bool _isOn;
    [ObservableProperty] private bool _isBusy;

    public string Name => Item.Name;
    public string Command => Item.Command;

    public string SourceLabel => Item.Source switch
    {
        StartupSource.RegistryRun => "Реестр",
        _ => "Папка автозагрузки"
    };

    public string ScopeLabel => Item.Scope == StartupScope.CurrentUser ? "Текущий пользователь" : "Все пользователи";

    public event EventHandler? Removed;

    public StartupItemViewModel(StartupItem item, StartupManager manager)
    {
        Item = item;
        _manager = manager;
        _isOn = item.IsEnabled;
    }

    partial void OnIsOnChanged(bool value)
    {
        if (IsBusy) return;
        _ = ToggleAsync(value);
    }

    private async Task ToggleAsync(bool value)
    {
        IsBusy = true;
        try
        {
            if (value) await _manager.EnableAsync(Item);
            else await _manager.DisableAsync(Item);
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task RemoveAsync()
    {
        IsBusy = true;
        try
        {
            await _manager.RemoveAsync(Item);
            Removed?.Invoke(this, EventArgs.Empty);
        }
        finally { IsBusy = false; }
    }
}
