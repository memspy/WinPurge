namespace WinPurge.Core;

public abstract class JunkCategoryBase : IJunkCategory
{
    public abstract string Id { get; }
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract JunkRisk Risk { get; }
    public virtual bool RequiresAdmin => false;
    public virtual bool RecommendedByDefault => Risk == JunkRisk.Safe;

    protected abstract IEnumerable<(string Path, string Pattern, bool Recursive)> GetTargets();

    public virtual Task<CategoryScanInfo> ScanAsync(CancellationToken ct = default)
    {
        long size = 0;
        foreach (var (path, pattern, recursive) in GetTargets())
        {
            ct.ThrowIfCancellationRequested();
            size += FileSystemHelper.GetSize(FileSystemHelper.ExpandEnv(path), pattern, recursive);
        }
        return Task.FromResult(new CategoryScanInfo { SizeBytes = size });
    }

    public virtual Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default)
    {
        var results = new List<CategoryCleanResult>();
        foreach (var (path, pattern, recursive) in GetTargets())
        {
            ct.ThrowIfCancellationRequested();
            results.Add(FileSystemHelper.ClearDirectoryContents(FileSystemHelper.ExpandEnv(path), pattern, recursive));
        }
        return Task.FromResult(CategoryCleanResult.Combine(results));
    }
}
