namespace WinPurge.Core.Startup;

public enum StartupSource { RegistryRun, StartupFolder }
public enum StartupScope { CurrentUser, AllUsers }

public sealed class StartupItem
{
    public required string Name { get; init; }
    public required string Command { get; init; }
    public required StartupSource Source { get; init; }
    public required StartupScope Scope { get; init; }
    public required bool IsEnabled { get; init; }
    internal string? RegistryPath { get; init; }
    internal bool IsLocalMachineHive { get; init; }
}
