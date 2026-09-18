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
    [ObservableProperty] private bool _isScanning;
    [ObservableProperty] private string _status = LocalizationManager.T("cleanup.status.not-checked");

    public string Name => Category.Name;
    public string Description => Category.Description;
    public bool RequiresAdmin => Category.RequiresAdmin;

    public string RiskLabel => Category.Risk switch
    {
        JunkRisk.Safe => LocalizationManager.T("common.risk.safe"),
        JunkRisk.Caution => LocalizationManager.T("common.risk.caution"),
        _ => LocalizationManager.T("common.risk.advanced")
    };

    public string SizeLabel => FormatSize(SizeBytes);

    public CategoryItemViewModel(IJunkCategory category)
    {
        Category = category;
        IsSelected = category.RecommendedByDefault;
        LocalizationManager.LanguageChanged += OnLanguageChanged;
    }

    private void OnLanguageChanged() => OnPropertyChanged((string?)null);

    partial void OnSizeBytesChanged(long value) => OnPropertyChanged(nameof(SizeLabel));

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
