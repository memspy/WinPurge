using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.App.Services;
using WinPurge.Core;
using WinPurge.Core.Localization;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public partial class CleanupViewModel : ObservableObject
{
    public ObservableCollection<CategoryItemViewModel> Categories { get; }

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = LocalizationManager.T("cleanup.status.default");
    [ObservableProperty] private long _totalSelectedBytes;
    [ObservableProperty] private double _progress;

    public string TotalSelectedLabel => string.Format(LocalizationManager.T("cleanup.total-selected"), CategoryItemViewModel.FormatSize(TotalSelectedBytes));
    public string ScanButtonLabel => LocalizationManager.T("cleanup.button.scan");
    public string CleanButtonLabel => LocalizationManager.T("cleanup.button.clean");

    public CleanupViewModel()
    {
        Categories = new ObservableCollection<CategoryItemViewModel>(
            CategoryRegistry.All.Select(c => new CategoryItemViewModel(c)));

        foreach (var item in Categories)
        {
            item.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(CategoryItemViewModel.IsSelected) or nameof(CategoryItemViewModel.SizeBytes))
                    RecalculateTotal();
            };
        }

        LocalizationManager.LanguageChanged += OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        OnPropertyChanged((string?)null);
        OnPropertyChanged(nameof(TotalSelectedLabel));
    }

    private void RecalculateTotal()
    {
        TotalSelectedBytes = Categories.Where(c => c.IsSelected).Sum(c => c.SizeBytes);
        OnPropertyChanged(nameof(TotalSelectedLabel));
    }

    [RelayCommand]
    private async Task ScanAsync()
    {
        IsBusy = true;
        StatusMessage = LocalizationManager.T("cleanup.status.scanning");
        Progress = 0;

        var total = Categories.Count;
        var done = 0;

        foreach (var item in Categories)
        {
            item.IsScanning = true;
            try
            {
                var info = await item.Category.ScanAsync();
                item.SizeBytes = info.SizeBytes;
                item.ItemCount = info.ItemCount;
                item.Status = info.SizeBytes > 0
                    ? LocalizationManager.T("cleanup.status.junk-found")
                    : LocalizationManager.T("cleanup.status.clean");
            }
            catch (Exception ex)
            {
                item.Status = string.Format(LocalizationManager.T("cleanup.status.error"), ex.Message);
            }
            finally
            {
                item.IsScanning = false;
                done++;
                Progress = (double)done / total;
            }
        }

        RecalculateTotal();
        StatusMessage = LocalizationManager.T("cleanup.status.scan-done");
        IsBusy = false;
    }

    [RelayCommand]
    private async Task CleanAsync()
    {
        var toClean = Categories.Where(c => c.IsSelected && c.SizeBytes > 0).ToList();
        if (toClean.Count == 0) return;

        if (AppSettingsProvider.Current.ConfirmDestructiveActions &&
            toClean.Any(c => c.Category.Risk == JunkRisk.Advanced))
        {
            var confirmed = await ConfirmationDialog.ShowAsync(
                LocalizationManager.T("cleanup.confirm.title"),
                LocalizationManager.T("cleanup.confirm.message"));
            if (!confirmed) return;
        }

        IsBusy = true;
        Progress = 0;
        long freedTotal = 0;
        var done = 0;

        foreach (var item in toClean)
        {
            StatusMessage = string.Format(LocalizationManager.T("cleanup.status.cleaning"), item.Name);
            try
            {
                var result = await item.Category.CleanAsync();
                freedTotal += result.FreedBytes;
                item.SizeBytes = 0;
                item.ItemCount = 0;
                item.Status = result.SkippedCount > 0
                    ? string.Format(LocalizationManager.T("cleanup.status.cleaned-skipped"), result.SkippedCount)
                    : LocalizationManager.T("cleanup.status.cleaned");
            }
            catch (Exception ex)
            {
                item.Status = string.Format(LocalizationManager.T("cleanup.status.error"), ex.Message);
            }
            finally
            {
                done++;
                Progress = (double)done / toClean.Count;
            }
        }

        RecalculateTotal();
        StatusMessage = string.Format(LocalizationManager.T("cleanup.status.freed"), CategoryItemViewModel.FormatSize(freedTotal));
        IsBusy = false;
    }
}
