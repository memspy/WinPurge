using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class LogFilesCategory : JunkCategoryBase
{
    public override string Id => "log-files";
    public override string Name => LocalizationManager.T("category.log-files.name");
    public override string Description => LocalizationManager.T("category.log-files.description");
    public override JunkRisk Risk => JunkRisk.Caution;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\Logs\CBS", "*.log", false);
        yield return (@"C:\Windows\Logs\DISM", "*.log", false);
    }
}
