namespace WinPurge.Core.Categories;

public sealed class MemoryDumpsCategory : JunkCategoryBase
{
    public override string Id => "memory-dumps";
    public override string Name => "Дампы памяти";
    public override string Description => "Minidump-файлы и MEMORY.DMP, оставшиеся после сбоев системы";
    public override JunkRisk Risk => JunkRisk.Caution;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\Minidump", "*.dmp", false);
        yield return (@"C:\Windows", "MEMORY.DMP", false);
    }
}
