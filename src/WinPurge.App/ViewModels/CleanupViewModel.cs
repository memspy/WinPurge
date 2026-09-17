using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.App.Services;
using WinPurge.Core;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public partial class CleanupViewModel : ObservableObject
{
    public ObservableCollection<CategoryItemViewModel> Categories { get; }

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "Нажмите «Проверить», чтобы найти мусор";
    [ObservableProperty] private long _totalSelectedBytes;
    [ObservableProperty] private double _progress;

    public string TotalSelectedLabel => CategoryItemViewModel.FormatSize(TotalSelectedBytes);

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
        StatusMessage = "Проверка...";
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
                item.Status = info.SizeBytes > 0 ? "Найден мусор" : "Чисто";
            }
            catch (Exception ex)
            {
                item.Status = $"Ошибка: {ex.Message}";
            }
            finally
            {
                item.IsScanning = false;
                done++;
                Progress = (double)done / total;
            }
        }

        RecalculateTotal();
        StatusMessage = "Проверка завершена";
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
                "Подтвердите очистку",
                "В выбранных категориях есть необратимые действия (например, Windows.old — без возможности откатиться на прошлую версию Windows). Продолжить?");
            if (!confirmed) return;
        }

        IsBusy = true;
        Progress = 0;
        long freedTotal = 0;
        var done = 0;

        foreach (var item in toClean)
        {
            StatusMessage = $"Очистка: {item.Name}...";
            try
            {
                var result = await item.Category.CleanAsync();
                freedTotal += result.FreedBytes;
                item.SizeBytes = 0;
                item.ItemCount = 0;
                item.Status = result.SkippedCount > 0
                    ? $"Очищено, пропущено файлов: {result.SkippedCount}"
                    : "Очищено";
            }
            catch (Exception ex)
            {
                item.Status = $"Ошибка: {ex.Message}";
            }
            finally
            {
                done++;
                Progress = (double)done / toClean.Count;
            }
        }

        RecalculateTotal();
        StatusMessage = $"Освобождено: {CategoryItemViewModel.FormatSize(freedTotal)}";
        IsBusy = false;
    }
}
