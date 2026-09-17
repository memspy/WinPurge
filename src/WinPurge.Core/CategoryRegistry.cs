using WinPurge.Core.Categories;

namespace WinPurge.Core;

public static class CategoryRegistry
{
    public static IReadOnlyList<IJunkCategory> All { get; } = new List<IJunkCategory>
    {
        new TempFilesCategory(),
        new WindowsUpdateCacheCategory(),
        new DeliveryOptimizationCategory(),
        new RecycleBinCategory(),
        new ThumbnailCacheCategory(),
        new ErrorReportingCategory(),
        new MemoryDumpsCategory(),
        new BrowserCacheCategory(),
        new LogFilesCategory(),
        new FontCacheCategory(),
        new DnsCacheCategory(),
        new WindowsOldCategory(),
    };
}
