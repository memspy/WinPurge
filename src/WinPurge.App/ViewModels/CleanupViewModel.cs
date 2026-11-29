using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WinPurge.App.Services;
using WinPurge.Core;
using WinPurge.Core.Settings;

namespace WinPurge.App.ViewModels;

public partial class CleanupViewModel : PageViewModelBase
{
    private const int MaxParallelScans = 4;

    private sealed record ScanOutcome(CategoryItemViewModel Item, CategoryScanInfo? Info, string? Error);

    private CancellationTokenSource? _scanCts;
    private bool _suspendTotals;

    public ObservableCollection<CategoryItemViewModel> Categories { get; }

    [ObservableProperty] private long _totalSelectedBytes;
    [ObservableProperty] private bool _isScanning;

    protected override string TitleKey => "nav.cleanup";

    public string TotalSelectedLabel => T("cleanup.total-selected", CategoryItemViewModel.FormatSize(TotalSelectedBytes));
    public string ScanButtonLabel => T("cleanup.button.scan");
    public string CleanButtonLabel => T("cleanup.button.clean");
    public string StopButtonLabel => T("cleanup.button.stop");

    public CleanupViewModel()
    {
        StatusMessage = T("cleanup.status.default");

        Categories = new ObservableCollection<CategoryItemViewModel>(
            CategoryRegistry.All.Select(c => new CategoryItemViewModel(c)));

        foreach (var item in Categories)
            item.PropertyChanged += OnItemPropertyChanged;
    }

    protected override void OnLocalizationChanged()
    {
        foreach (var item in Categories) item.RefreshLocalization();
        base.OnLocalizationChanged();
    }

    private void OnItemPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CategoryItemViewModel.IsSelected) or nameof(CategoryItemViewModel.SizeBytes))
            RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        if (_suspendTotals) return;
        TotalSelectedBytes = Categories.Where(c => c.IsSelected).Sum(c => c.SizeBytes);
        OnPropertyChanged(nameof(TotalSelectedLabel));
    }

    [RelayCommand]
    private async Task ScanAsync()
    {
        if (IsBusy) return;

        _scanCts = new CancellationTokenSource();
        var ct = _scanCts.Token;
        IsScanning = true;
        BeginBusy(T("cleanup.status.scanning"));
        foreach (var item in Categories) item.IsWorking = true;

        var total = Categories.Count;
        var completed = 0;

        try
        {
            using var gate = new SemaphoreSlim(MaxParallelScans);
            var scans = Categories
                .Select(item => ScanOneAsync(item, gate, ct, () => Progress = (double)(++completed) / total))
                .ToList();

            var outcomes = await Task.WhenAll(scans);
            ApplyOutcomes(outcomes);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = T("cleanup.status.stopped");
        }
        finally
        {
            foreach (var item in Categories) item.IsWorking = false;
            _scanCts?.Dispose();
            _scanCts = null;
            IsScanning = false;
            EndBusy();
        }
    }

    private static async Task<ScanOutcome> ScanOneAsync(
        CategoryItemViewModel item, SemaphoreSlim gate, CancellationToken ct, Action onCompleted)
    {
        await gate.WaitAsync(ct);
        try
        {
            var info = await item.Category.ScanAsync(ct);
            return new ScanOutcome(item, info, null);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex) { return new ScanOutcome(item, null, ex.Message); }
        finally
        {
            gate.Release();
            onCompleted();
        }
    }

    private void ApplyOutcomes(IReadOnlyList<ScanOutcome> outcomes)
    {
        long found = 0;

        _suspendTotals = true;
        try
        {
            foreach (var outcome in outcomes)
            {
                if (outcome.Info is { } info)
                {
                    outcome.Item.ApplyScan(info);
                    found += info.SizeBytes;
                }
                else
                {
                    outcome.Item.ApplyScanError(outcome.Error ?? string.Empty);
                }
            }
        }
        finally { _suspendTotals = false; }

        RecalculateTotal();
        StatusMessage = T("cleanup.status.scan-summary", CategoryItemViewModel.FormatSize(found));
    }

    [RelayCommand]
    private void StopScan() => _scanCts?.Cancel();

    [RelayCommand]
    private async Task CleanAsync()
    {
        if (IsBusy) return;

        var toClean = Categories.Where(c => c.IsSelected && c.SizeBytes > 0).ToList();
        if (toClean.Count == 0) return;

        if (AppSettingsProvider.Current.ConfirmDestructiveActions &&
            toClean.Any(c => c.Category.Risk == JunkRisk.Advanced))
        {
            var confirmed = await ConfirmationDialog.ShowAsync(
                T("cleanup.confirm.title"),
                T("cleanup.confirm.message"));
            if (!confirmed) return;
        }

        BeginBusy(string.Empty);
        long freedTotal = 0;
        var done = 0;

        try
        {
            foreach (var item in toClean)
            {
                StatusMessage = T("cleanup.status.cleaning", item.Name);
                item.IsWorking = true;
                try
                {
                    var result = await Task.Run(() => item.Category.CleanAsync());
                    freedTotal += result.FreedBytes;
                    item.ApplyCleanResult(result);
                }
                catch (Exception ex)
                {
                    item.ApplyScanError(ex.Message);
                }
                finally
                {
                    item.IsWorking = false;
                    Progress = (double)(++done) / toClean.Count;
                }
            }

            StatusMessage = T("cleanup.status.freed", CategoryItemViewModel.FormatSize(freedTotal));
        }
        finally
        {
            EndBusy();
        }
    }
}
