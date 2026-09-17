using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core;

namespace WinPurge.App.ViewModels;

public partial class CategoryItemViewModel : ObservableObject
{
    public IJunkCategory Category { get; }

    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private long _sizeBytes;
    [ObservableProperty] private int _itemCount;
    [ObservableProperty] private bool _isScanning;
    [ObservableProperty] private string _status = "Не проверено";

    public string Name => Category.Name;
    public string Description => Category.Description;
    public bool RequiresAdmin => Category.RequiresAdmin;

    public string RiskLabel => Category.Risk switch
    {
        JunkRisk.Safe => "Безопасно",
        JunkRisk.Caution => "Требует внимания",
        _ => "Для опытных"
    };

    public string SizeLabel => FormatSize(SizeBytes);

    public CategoryItemViewModel(IJunkCategory category)
    {
        Category = category;
        IsSelected = category.RecommendedByDefault;
    }

    partial void OnSizeBytesChanged(long value) => OnPropertyChanged(nameof(SizeLabel));

    public static string FormatSize(long bytes)
    {
        string[] units = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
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
