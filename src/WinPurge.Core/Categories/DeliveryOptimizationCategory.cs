using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class DeliveryOptimizationCategory : JunkCategoryBase
{
    public override string Id => "delivery-optimization";
    public override string Name => LocalizationManager.T("category.delivery-optimization.name");
    public override string Description => LocalizationManager.T("category.delivery-optimization.description");
    public override JunkRisk Risk => JunkRisk.Safe;
    public override bool RequiresAdmin => true;

    protected override IEnumerable<(string, string, bool)> GetTargets()
    {
        yield return (@"C:\Windows\ServiceProfiles\NetworkService\AppData\Local\Microsoft\Windows\DeliveryOptimization\Cache", "*", true);
    }

    public override async Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default)
    {
        var result = await base.CleanAsync(ct);

        if (result.SkippedCount > 0)
        {
            var (_, _, error) = await PowerShellRunner.RunAsync("Delete-DeliveryOptimizationCache -Force", ct);
            if (!string.IsNullOrWhiteSpace(error))
                result.Errors.Add($"Delete-DeliveryOptimizationCache: {error}");
        }

        return result;
    }
}
