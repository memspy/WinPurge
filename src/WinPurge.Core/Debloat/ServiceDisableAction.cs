using System.ServiceProcess;
using WinPurge.Core.Localization;

namespace WinPurge.Core.Debloat;

public sealed class ServiceDisableAction : IDebloatAction
{
    private readonly string _serviceName;
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    public string Id => $"service-{_serviceName}";
    public string Name => LocalizationManager.T(_nameKey);
    public string Description => LocalizationManager.T(_descriptionKey);
    public DebloatCategory Category => DebloatCategory.Privacy;
    public bool RequiresAdmin => true;
    public bool IsReversible => true;
    public bool RecommendedByDefault { get; }

    public ServiceDisableAction(string serviceName, string nameKey, string descriptionKey, bool recommendedByDefault = true)
    {
        _serviceName = serviceName;
        _nameKey = nameKey;
        _descriptionKey = descriptionKey;
        RecommendedByDefault = recommendedByDefault;
    }

    public bool IsApplied(SystemSnapshot snapshot)
    {
        try
        {
            using var service = new ServiceController(_serviceName);
            return service.StartType == ServiceStartMode.Disabled;
        }
        catch { return false; }
    }

    public async Task ApplyAsync(CancellationToken ct = default)
    {
        var service = ServiceHelper.TryOpen(_serviceName);
        if (service != null) await ServiceHelper.StopAsync(service, ct);
        await PowerShellRunner.RunProcessAsync("sc.exe", $"config \"{_serviceName}\" start= disabled", ct);
    }

    public Task RevertAsync(CancellationToken ct = default) =>
        PowerShellRunner.RunProcessAsync("sc.exe", $"config \"{_serviceName}\" start= demand", ct);
}
