namespace WinPurge.Core.Categories;

public sealed class ThumbnailCacheCategory : JunkCategoryBase
{
    public override string Id => "thumbnail-cache";
    public override string Name => "Кэш эскизов";
    public override string Description => "Файлы миниатюр Проводника (thumbcache_*.db, iconcache_*.db)";
    public override JunkRisk Risk => JunkRisk.Safe;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"%LocalAppData%\Microsoft\Windows\Explorer", "thumbcache_*.db", false);
        yield return (@"%LocalAppData%\Microsoft\Windows\Explorer", "iconcache_*.db", false);
    }
}
