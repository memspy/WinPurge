namespace WinPurge.Core.Categories;

public sealed class ErrorReportingCategory : JunkCategoryBase
{
    public override string Id => "error-reporting";
    public override string Name => "Отчёты об ошибках Windows";
    public override string Description => "Архив и очередь Windows Error Reporting, дампы приложений (%LocalAppData%\\CrashDumps)";
    public override JunkRisk Risk => JunkRisk.Safe;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\ProgramData\Microsoft\Windows\WER\ReportQueue", "*", true);
        yield return (@"C:\ProgramData\Microsoft\Windows\WER\ReportArchive", "*", true);
        yield return (@"%LocalAppData%\CrashDumps", "*", true);
    }
}
