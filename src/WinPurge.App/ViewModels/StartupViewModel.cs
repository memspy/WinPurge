using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.Core.Startup;

namespace WinPurge.App.ViewModels;

public partial class StartupViewModel : PageViewModelBase
{
    private readonly StartupManager _manager = new();

    [ObservableProperty] private ObservableCollection<StartupItemViewModel> _items = new();

    protected override string TitleKey => "nav.startup";

    public string RefreshButtonLabel => T("startup.button.refresh");

    public StartupViewModel()
    {
        StatusMessage = T("startup.status.default");
        _ = RefreshAsync();
    }

    protected override void OnLocalizationChanged()
    {
        foreach (var item in Items) item.RefreshLocalization();
        base.OnLocalizationChanged();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        if (IsBusy) return;
        BeginBusy(T("startup.status.loading"), indeterminate: true);

        try
        {
            var loaded = await Task.Run(() => _manager.GetItemsAsync());

            var fresh = new ObservableCollection<StartupItemViewModel>();
            foreach (var item in loaded)
            {
                var vm = new StartupItemViewModel(item, _manager);
                vm.Removed += OnItemRemoved;
                fresh.Add(vm);
            }

            foreach (var old in Items) old.Removed -= OnItemRemoved;
            Items = fresh;

            StatusMessage = T("startup.status.found", fresh.Count);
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

    private void OnItemRemoved(object? sender, EventArgs e)
    {
        if (sender is not StartupItemViewModel vm) return;
        vm.Removed -= OnItemRemoved;
        Items.Remove(vm);
        StatusMessage = T("startup.status.found", Items.Count);
    }
}
