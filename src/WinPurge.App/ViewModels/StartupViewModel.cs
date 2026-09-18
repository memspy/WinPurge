using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.Core.Localization;
using WinPurge.Core.Startup;

namespace WinPurge.App.ViewModels;

public partial class StartupViewModel : ObservableObject
{
    private readonly StartupManager _manager = new();

    public ObservableCollection<StartupItemViewModel> Items { get; } = new();

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = LocalizationManager.T("startup.status.default");

    public string RefreshButtonLabel => LocalizationManager.T("startup.button.refresh");

    public StartupViewModel()
    {
        LocalizationManager.LanguageChanged += OnLanguageChanged;
        _ = RefreshAsync();
    }

    private void OnLanguageChanged() => OnPropertyChanged((string?)null);

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        StatusMessage = LocalizationManager.T("startup.status.loading");

        foreach (var old in Items) old.Removed -= OnItemRemoved;
        Items.Clear();

        var items = await _manager.GetItemsAsync();
        foreach (var item in items)
        {
            var vm = new StartupItemViewModel(item, _manager);
            vm.Removed += OnItemRemoved;
            Items.Add(vm);
        }

        StatusMessage = string.Format(LocalizationManager.T("startup.status.found"), Items.Count);
        IsBusy = false;
    }

    private void OnItemRemoved(object? sender, EventArgs e)
    {
        if (sender is StartupItemViewModel vm)
            Items.Remove(vm);
    }
}
