namespace WinPurge.Core;

public interface IJunkCategory
{
    string Id { get; }
    string Name { get; }
    string Description { get; }
    JunkRisk Risk { get; }
    bool RequiresAdmin { get; }
    bool RecommendedByDefault { get; }

    Task<CategoryScanInfo> ScanAsync(CancellationToken ct = default);
    Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default);
}
