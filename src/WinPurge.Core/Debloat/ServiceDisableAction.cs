namespace WinPurge.Core.Debloat;

public sealed class ServiceDisableAction : IDebloatAction
{
    private readonly string _serviceName;

    public string Id => $"service-{_serviceName}";
    public string Name { get; }
    public string Description { get; }
    public DebloatCategory Category => DebloatCategory.Privacy;
    public bool RequiresAdmin => true;
    public bool IsReversible => true;
    public bool RecommendedByDefault { get; }

    public ServiceDisableAction(string serviceName, string name, string description, bool recommendedByDefault = true)
    {
        _serviceName = serviceName;
        Name = name;
        Description = description;
        RecommendedByDefault = recommendedByDefault;
    }

    public async Task<bool> IsAppliedAsync()
    {
        var (_, output, _) = await PowerShellRunner.RunProcessAsync("sc.exe", $"qc \"{_serviceName}\"");
        return output.Contains("DISABLED", StringComparison.OrdinalIgnoreCase);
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
