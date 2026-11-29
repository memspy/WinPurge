namespace WinPurge.Core.Debloat;

public interface IDebloatAction
{
    string Id { get; }
    string Name { get; }
    string Description { get; }
    DebloatCategory Category { get; }
    bool RequiresAdmin { get; }
    bool IsReversible { get; }
    bool RecommendedByDefault { get; }

    bool IsApplied(SystemSnapshot snapshot);
    Task ApplyAsync(CancellationToken ct = default);
    Task RevertAsync(CancellationToken ct = default);
}
