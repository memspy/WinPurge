using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class FontCacheCategory : JunkCategoryBase
{
    public override string Id => "font-cache";
    public override string Name => LocalizationManager.T("category.font-cache.name");
    public override string Description => LocalizationManager.T("category.font-cache.description");
    public override JunkRisk Risk => JunkRisk.Caution;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\ServiceProfiles\LocalService\AppData\Local\FontCache", "*.dat", false);
    }

    public override async Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default)
    {
        var service = ServiceHelper.TryOpen("FontCache");
        var wasRunning = service?.Status == System.ServiceProcess.ServiceControllerStatus.Running;
        if (service != null && wasRunning) await ServiceHelper.StopAsync(service, ct);

        var result = await base.CleanAsync(ct);

        if (service != null && wasRunning) await ServiceHelper.StartAsync(service, ct);
        return result;
    }
}
