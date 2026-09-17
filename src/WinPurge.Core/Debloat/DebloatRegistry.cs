namespace WinPurge.Core.Debloat;

public static class DebloatRegistry
{
    public static IReadOnlyList<IDebloatAction> All { get; } =
        BloatwareCatalog.All
            .Concat(TweakCatalog.All)
            .Concat(TelemetryTaskCatalog.All)
            .Concat(ServiceCatalog.All)
            .ToList();
}
