using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class DnsCacheCategory : IJunkCategory
{
    public string Id => "dns-cache";
    public string Name => LocalizationManager.T("category.dns-cache.name");
    public string Description => LocalizationManager.T("category.dns-cache.description");
    public JunkRisk Risk => JunkRisk.Safe;
    public bool RequiresAdmin => false;
    public bool RecommendedByDefault => false;

    public Task<CategoryScanInfo> ScanAsync(CancellationToken ct = default) =>
        Task.FromResult(new CategoryScanInfo());

    public async Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default)
    {
        var result = new CategoryCleanResult();
        var (exitCode, _, error) = await PowerShellRunner.RunProcessAsync("ipconfig", "/flushdns", ct);
        if (exitCode != 0 && !string.IsNullOrWhiteSpace(error))
            result.Errors.Add(error);
        return result;
    }
}
