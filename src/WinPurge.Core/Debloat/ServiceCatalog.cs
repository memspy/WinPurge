namespace WinPurge.Core.Debloat;

public static class ServiceCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new ServiceDisableAction("DiagTrack", "Connected User Experiences and Telemetry",
            "Основная служба сбора телеметрии Windows"),
        new ServiceDisableAction("dmwappushservice", "WAP Push Message Routing",
            "Используется для доставки push-уведомлений диагностики"),
    };
}
