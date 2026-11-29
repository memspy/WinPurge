namespace WinPurge.Core.Debloat;

public sealed class SystemSnapshot
{
    private const string PackagesMarker = "#APPX";
    private const string TasksMarker = "#TASKS";

    private const string CaptureScript =
        "$ErrorActionPreference = 'SilentlyContinue'\n" +
        "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8\n" +
        "'" + PackagesMarker + "'\n" +
        "Get-AppxPackage -AllUsers | ForEach-Object { $_.Name }\n" +
        "'" + TasksMarker + "'\n" +
        "Get-ScheduledTask -TaskPath '\\Microsoft\\Windows\\*' | ForEach-Object { $_.TaskPath + $_.TaskName + '|' + [string]$_.State }\n";

    private readonly HashSet<string> _packages = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _taskStates = new(StringComparer.OrdinalIgnoreCase);

    public bool PackagesKnown { get; private set; }
    public bool TasksKnown { get; private set; }

    public static SystemSnapshot Empty { get; } = new();

    public bool IsPackageInstalled(string packageName) => _packages.Contains(packageName);

    public bool IsTaskDisabled(string taskPath) =>
        _taskStates.TryGetValue(taskPath, out var state) &&
        state.Equals("Disabled", StringComparison.OrdinalIgnoreCase);

    public static async Task<SystemSnapshot> CaptureAsync(CancellationToken ct = default)
    {
        var snapshot = new SystemSnapshot();

        try
        {
            var (exitCode, output, _) = await PowerShellRunner.RunEncodedAsync(CaptureScript, ct);
            if (exitCode == 0) snapshot.Parse(output);
        }
        catch (OperationCanceledException) { throw; }
        catch { }

        return snapshot;
    }

    private void Parse(string output)
    {
        var section = string.Empty;

        foreach (var raw in output.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;

            if (line is PackagesMarker or TasksMarker)
            {
                section = line;
                if (section == PackagesMarker) PackagesKnown = true;
                else TasksKnown = true;
                continue;
            }

            if (section == PackagesMarker)
            {
                _packages.Add(line);
            }
            else if (section == TasksMarker)
            {
                var separator = line.LastIndexOf('|');
                if (separator > 0)
                    _taskStates[line[..separator]] = line[(separator + 1)..];
            }
        }
    }
}
