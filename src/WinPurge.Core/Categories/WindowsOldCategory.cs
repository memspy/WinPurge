using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class WindowsOldCategory : JunkCategoryBase
{
    public override string Id => "windows-old";
    public override string Name => LocalizationManager.T("category.windows-old.name");
    public override string Description => LocalizationManager.T("category.windows-old.description");
    public override JunkRisk Risk => JunkRisk.Advanced;
    public override bool RequiresAdmin => true;
    public override bool RecommendedByDefault => false;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows.old", "*", true);
        yield return (@"C:\$Windows.~BT", "*", true);
        yield return (@"C:\$Windows.~WS", "*", true);
    }

    public override async Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default)
    {
        foreach (var (path, _, _) in GetTargets())
        {
            if (Directory.Exists(path))
                await TakeOwnershipAsync(path, ct);
        }
        return await base.CleanAsync(ct);
    }

    private static async Task TakeOwnershipAsync(string path, CancellationToken ct)
    {
        await PowerShellRunner.RunProcessAsync("takeown.exe", $"/F \"{path}\" /R /D Y", ct);
        await PowerShellRunner.RunProcessAsync("icacls.exe", $"\"{path}\" /grant *S-1-5-32-544:F /T /C", ct);
    }
}
