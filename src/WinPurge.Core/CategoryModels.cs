namespace WinPurge.Core;

public sealed class CategoryScanInfo
{
    public long SizeBytes { get; set; }
    public int ItemCount { get; set; }
}

public sealed class CategoryCleanResult
{
    public long FreedBytes { get; set; }
    public int DeletedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> Errors { get; } = new();

    public static CategoryCleanResult Combine(IEnumerable<CategoryCleanResult> parts)
    {
        var total = new CategoryCleanResult();
        foreach (var p in parts)
        {
            total.FreedBytes += p.FreedBytes;
            total.DeletedCount += p.DeletedCount;
            total.SkippedCount += p.SkippedCount;
            total.Errors.AddRange(p.Errors);
        }
        return total;
    }
}
