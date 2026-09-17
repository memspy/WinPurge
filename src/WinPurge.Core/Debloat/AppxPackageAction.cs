namespace WinPurge.Core.Debloat;

public sealed class AppxPackageAction : IDebloatAction
{
    private readonly string _packageName;

    public string Id => $"appx-{_packageName}";
    public string Name { get; }
    public string Description { get; }
    public DebloatCategory Category => DebloatCategory.Apps;
    public bool RequiresAdmin => true;
    public bool IsReversible => false;
    public bool RecommendedByDefault { get; }

    public AppxPackageAction(string packageName, string displayName, bool recommendedByDefault = true)
    {
        _packageName = packageName;
        Name = displayName;
        Description = packageName;
        RecommendedByDefault = recommendedByDefault;
    }

    public async Task<bool> IsAppliedAsync()
    {
        var (_, output, _) = await PowerShellRunner.RunAsync(
            $"if (Get-AppxPackage -Name '{_packageName}' -AllUsers -ErrorAction SilentlyContinue) {{ 'present' }} else {{ 'absent' }}");
        return output.Trim().Equals("absent", StringComparison.OrdinalIgnoreCase);
    }

    public Task ApplyAsync(CancellationToken ct = default) => PowerShellRunner.RunAsync(
        $"Get-AppxPackage -Name '{_packageName}' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; " +
        $"Get-AppxProvisionedPackage -Online | Where-Object DisplayName -EQ '{_packageName}' | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue",
        ct);

    public Task RevertAsync(CancellationToken ct = default) => Task.CompletedTask;
}
