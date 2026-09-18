using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class ThumbnailCacheCategory : JunkCategoryBase
{
    public override string Id => "thumbnail-cache";
    public override string Name => LocalizationManager.T("category.thumbnail-cache.name");
    public override string Description => LocalizationManager.T("category.thumbnail-cache.description");
    public override JunkRisk Risk => JunkRisk.Safe;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"%LocalAppData%\Microsoft\Windows\Explorer", "thumbcache_*.db", false);
        yield return (@"%LocalAppData%\Microsoft\Windows\Explorer", "iconcache_*.db", false);
    }
}
