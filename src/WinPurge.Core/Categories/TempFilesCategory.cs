using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class TempFilesCategory : JunkCategoryBase
{
    public override string Id => "temp-files";
    public override string Name => LocalizationManager.T("category.temp-files.name");
    public override string Description => LocalizationManager.T("category.temp-files.description");
    public override JunkRisk Risk => JunkRisk.Safe;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return ("%TEMP%", "*", true);
        yield return (@"C:\Windows\Temp", "*", true);
    }
}
