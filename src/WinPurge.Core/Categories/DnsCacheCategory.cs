namespace WinPurge.Core.Categories;

public sealed class DnsCacheCategory : IJunkCategory
{
    public string Id => "dns-cache";
    public string Name => "Кэш DNS";
    public string Description => "Сброс кэша DNS-резолвера (ipconfig /flushdns). Размер не показывается — это не файлы на диске";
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
