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

    public virtual Task<CategoryScanInfo> ScanAsync(CancellationToken ct = default) =>
        Task.Run(() =>
        {
            long bytes = 0;
            var files = 0;

            foreach (var (path, pattern, recursive) in GetTargets())
            {
                ct.ThrowIfCancellationRequested();
                var stats = FileSystemHelper.Measure(FileSystemHelper.ExpandEnv(path), pattern, recursive, ct);
                bytes += stats.Bytes;
                files += stats.Files;
            }

            return new CategoryScanInfo { SizeBytes = bytes, ItemCount = files };
        }, ct);

    public virtual Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default) =>
        Task.Run(() =>
        {
            var results = new List<CategoryCleanResult>();
            foreach (var (path, pattern, recursive) in GetTargets())
            {
                ct.ThrowIfCancellationRequested();
                results.Add(FileSystemHelper.ClearDirectoryContents(
                    FileSystemHelper.ExpandEnv(path), pattern, recursive, ct: ct));
            }
            return CategoryCleanResult.Combine(results);
        }, ct);
}
