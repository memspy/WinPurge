namespace WinPurge.Core.Debloat;

public static class ServiceCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new ServiceDisableAction("DiagTrack", "service.diagtrack.name", "service.diagtrack.description"),
        new ServiceDisableAction("dmwappushservice", "service.dmwappush.name", "service.dmwappush.description"),
    };
}
