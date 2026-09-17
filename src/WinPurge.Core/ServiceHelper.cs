using System.ServiceProcess;

namespace WinPurge.Core;

public static class ServiceHelper
{
    public static ServiceController? TryOpen(string serviceName)
    {
        try
        {
            var sc = new ServiceController(serviceName);
            _ = sc.Status;
            return sc;
        }
        catch { return null; }
    }

    public static async Task StopAsync(ServiceController service, CancellationToken ct, int timeoutSeconds = 15)
    {
        try
        {
            if (service.Status is ServiceControllerStatus.Stopped or ServiceControllerStatus.StopPending) return;
            service.Stop();
            await Task.Run(() => service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(timeoutSeconds)), ct);
        }
        catch { }
    }

    public static async Task StartAsync(ServiceController service, CancellationToken ct, int timeoutSeconds = 15)
    {
        try
        {
            service.Refresh();
            if (service.Status is ServiceControllerStatus.Running or ServiceControllerStatus.StartPending) return;
            service.Start();
            await Task.Run(() => service.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(timeoutSeconds)), ct);
        }
        catch { }
    }
}
