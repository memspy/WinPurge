using WinPurge.Core.Localization;

namespace WinPurge.Core.Debloat;

public sealed class ScheduledTaskAction : IDebloatAction
{
    private readonly string _taskPath;
    private readonly string _nameKey;

    public string Id => $"task-{_taskPath}";
    public string Name => LocalizationManager.T(_nameKey);
    public string Description => _taskPath;
    public DebloatCategory Category => DebloatCategory.Privacy;
    public bool RequiresAdmin => true;
    public bool IsReversible => true;
    public bool RecommendedByDefault => true;

    public ScheduledTaskAction(string taskPath, string nameKey)
    {
        _taskPath = taskPath;
        _nameKey = nameKey;
    }

    public bool IsApplied(SystemSnapshot snapshot) => snapshot.IsTaskDisabled(_taskPath);

    public Task ApplyAsync(CancellationToken ct = default) =>
        PowerShellRunner.RunProcessAsync("schtasks.exe", $"/Change /TN \"{_taskPath}\" /Disable", ct);

    public Task RevertAsync(CancellationToken ct = default) =>
        PowerShellRunner.RunProcessAsync("schtasks.exe", $"/Change /TN \"{_taskPath}\" /Enable", ct);
}
