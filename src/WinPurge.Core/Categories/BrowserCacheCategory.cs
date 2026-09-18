using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class BrowserCacheCategory : JunkCategoryBase
{
    public override string Id => "browser-cache";
    public override string Name => LocalizationManager.T("category.browser-cache.name");
    public override string Description => LocalizationManager.T("category.browser-cache.description");
    public override JunkRisk Risk => JunkRisk.Caution;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"%LocalAppData%\Microsoft\Edge\User Data\Default\Cache", "*", true);
        yield return (@"%LocalAppData%\Microsoft\Edge\User Data\Default\Code Cache", "*", true);
        yield return (@"%LocalAppData%\Google\Chrome\User Data\Default\Cache", "*", true);
        yield return (@"%LocalAppData%\Google\Chrome\User Data\Default\Code Cache", "*", true);

        foreach (var path in FindFirefoxCacheFolders())
            yield return (path, "*", true);
    }

    private static IEnumerable<string> FindFirefoxCacheFolders()
    {
        var profilesRoot = FileSystemHelper.ExpandEnv(@"%LocalAppData%\Mozilla\Firefox\Profiles");
        if (!Directory.Exists(profilesRoot)) yield break;

        foreach (var profile in Directory.EnumerateDirectories(profilesRoot))
        {
            var cache = Path.Combine(profile, "cache2");
            if (Directory.Exists(cache)) yield return cache;
        }
    }
}
