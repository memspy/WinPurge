namespace WinPurge.Core.Categories;

public sealed class LogFilesCategory : JunkCategoryBase
{
    public override string Id => "log-files";
    public override string Name => "Журналы CBS и DISM";
    public override string Description => "Логи установки компонентов Windows — не нужны, если вы не расследуете конкретную проблему прямо сейчас";
    public override JunkRisk Risk => JunkRisk.Caution;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\Logs\CBS", "*.log", false);
        yield return (@"C:\Windows\Logs\DISM", "*.log", false);
    }
}
