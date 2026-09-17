namespace WinPurge.Core.Categories;

public sealed class TempFilesCategory : JunkCategoryBase
{
    public override string Id => "temp-files";
    public override string Name => "Временные файлы";
    public override string Description => "Файлы из %TEMP% пользователя и C:\\Windows\\Temp";
    public override JunkRisk Risk => JunkRisk.Safe;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return ("%TEMP%", "*", true);
        yield return (@"C:\Windows\Temp", "*", true);
    }
}
