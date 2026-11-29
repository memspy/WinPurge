using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core;
using WinPurge.Core.Localization;

namespace WinPurge.App.ViewModels;

public partial class CategoryItemViewModel : ObservableObject
{
    public IJunkCategory Category { get; }

    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private long _sizeBytes;
    [ObservableProperty] private int _itemCount;
    [ObservableProperty] private bool _isScanned;
    [ObservableProperty] private bool _isWorking;
    [ObservableProperty] private string _status = string.Empty;

    public string Name => Category.Name;
    public string Description => Category.Description;
    public bool RequiresAdmin => Category.RequiresAdmin;
    public bool HasStatus => !string.IsNullOrEmpty(Status);

    public bool IsSafe => Category.Risk == JunkRisk.Safe;
    public bool IsCaution => Category.Risk == JunkRisk.Caution;
    public bool IsAdvanced => Category.Risk == JunkRisk.Advanced;

    public string RiskLabel => Category.Risk switch
    {
        JunkRisk.Safe => LocalizationManager.T("common.risk.safe"),
        JunkRisk.Caution => LocalizationManager.T("common.risk.caution"),
        _ => LocalizationManager.T("common.risk.advanced")
    };

    public string SizeLabel => IsScanned ? FormatSize(SizeBytes) : "—";

    public CategoryItemViewModel(IJunkCategory category)
    {
        Category = category;
        IsSelected = category.RecommendedByDefault;
    }

    public void RefreshLocalization() => OnPropertyChanged((string?)null);

    public void ApplyScan(CategoryScanInfo info)
    {
        SizeBytes = info.SizeBytes;
        ItemCount = info.ItemCount;
        IsScanned = true;
        Status = info.SizeBytes > 0
            ? LocalizationManager.T("cleanup.status.junk-found")
            : LocalizationManager.T("cleanup.status.clean");
    }

    public void ApplyScanError(string message)
    {
        Status = string.Format(LocalizationManager.T("cleanup.status.error"), message);
    }

    public void ApplyCleanResult(CategoryCleanResult result)
    {
        SizeBytes = 0;
        ItemCount = 0;
        IsScanned = true;
        Status = result.SkippedCount > 0
            ? string.Format(LocalizationManager.T("cleanup.status.cleaned-skipped"), result.SkippedCount)
            : LocalizationManager.T("cleanup.status.cleaned");
    }

    partial void OnSizeBytesChanged(long value) => OnPropertyChanged(nameof(SizeLabel));
    partial void OnIsScannedChanged(bool value) => OnPropertyChanged(nameof(SizeLabel));
    partial void OnStatusChanged(string value) => OnPropertyChanged(nameof(HasStatus));

    public static string FormatSize(long bytes)
    {
        string[] units =
        {
            LocalizationManager.T("common.unit.byte"),
            LocalizationManager.T("common.unit.kb"),
            LocalizationManager.T("common.unit.mb"),
            LocalizationManager.T("common.unit.gb"),
            LocalizationManager.T("common.unit.tb"),
        };
        double size = bytes;
        var unit = 0;
        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }
        return $"{size:0.##} {units[unit]}";
    }
}
