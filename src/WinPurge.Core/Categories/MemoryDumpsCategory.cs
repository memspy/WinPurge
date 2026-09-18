using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class MemoryDumpsCategory : JunkCategoryBase
{
    public override string Id => "memory-dumps";
    public override string Name => LocalizationManager.T("category.memory-dumps.name");
    public override string Description => LocalizationManager.T("category.memory-dumps.description");
    public override JunkRisk Risk => JunkRisk.Caution;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\Minidump", "*.dmp", false);
        yield return (@"C:\Windows", "MEMORY.DMP", false);
    }
}
