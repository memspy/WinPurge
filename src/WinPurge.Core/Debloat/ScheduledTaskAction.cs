namespace WinPurge.Core.Debloat;

public sealed class ScheduledTaskAction : IDebloatAction
{
    private readonly string _taskPath;

    public string Id => $"task-{_taskPath}";
    public string Name { get; }
    public string Description { get; }
    public DebloatCategory Category => DebloatCategory.Privacy;
    public bool RequiresAdmin => true;
    public bool IsReversible => true;
    public bool RecommendedByDefault => true;

    public ScheduledTaskAction(string taskPath, string name)
    {
        _taskPath = taskPath;
        Name = name;
        Description = taskPath;
    }

    public async Task<bool> IsAppliedAsync()
    {
        var (_, output, _) = await PowerShellRunner.RunProcessAsync("schtasks.exe", $"/Query /TN \"{_taskPath}\" /FO LIST /V");
        return output.Contains("Disabled", StringComparison.OrdinalIgnoreCase);
    }

    public Task ApplyAsync(CancellationToken ct = default) =>
        PowerShellRunner.RunProcessAsync("schtasks.exe", $"/Change /TN \"{_taskPath}\" /Disable", ct);

    public Task RevertAsync(CancellationToken ct = default) =>
        PowerShellRunner.RunProcessAsync("schtasks.exe", $"/Change /TN \"{_taskPath}\" /Enable", ct);
}
