using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class ErrorReportingCategory : JunkCategoryBase
{
    public override string Id => "error-reporting";
    public override string Name => LocalizationManager.T("category.error-reporting.name");
    public override string Description => LocalizationManager.T("category.error-reporting.description");
    public override JunkRisk Risk => JunkRisk.Safe;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\ProgramData\Microsoft\Windows\WER\ReportQueue", "*", true);
        yield return (@"C:\ProgramData\Microsoft\Windows\WER\ReportArchive", "*", true);
        yield return (@"%LocalAppData%\CrashDumps", "*", true);
    }
}
