namespace WinPurge.Core.Categories;

public sealed class WindowsUpdateCacheCategory : JunkCategoryBase
{
    public override string Id => "wu-cache";
    public override string Name => "Кэш Центра обновления Windows";
    public override string Description => "Скачанные, но уже установленные файлы обновлений";
    public override JunkRisk Risk => JunkRisk.Safe;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\SoftwareDistribution\Download", "*", true);
    }

    public override async Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default)
    {
        var wuauserv = ServiceHelper.TryOpen("wuauserv");
        var bits = ServiceHelper.TryOpen("bits");

        if (wuauserv != null) await ServiceHelper.StopAsync(wuauserv, ct);
        if (bits != null) await ServiceHelper.StopAsync(bits, ct);

        var result = await base.CleanAsync(ct);

        if (bits != null) await ServiceHelper.StartAsync(bits, ct);
        if (wuauserv != null) await ServiceHelper.StartAsync(wuauserv, ct);

        return result;
    }
}
