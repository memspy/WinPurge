using Microsoft.Win32;

namespace WinPurge.Core.Debloat;

public sealed class RemoveThisPcFolderAction : IDebloatAction
{
    private readonly string _keyPath64;
    private readonly string _keyPath32;

    public string Id { get; }
    public string Name { get; }
    public string Description => "Убирает папку из раздела \"Этот компьютер\" в Проводнике";
    public DebloatCategory Category => DebloatCategory.Explorer;
    public bool RequiresAdmin => true;
    public bool IsReversible => true;
    public bool RecommendedByDefault { get; }

    public RemoveThisPcFolderAction(string id, string name, string guid, bool recommendedByDefault)
    {
        Id = id;
        Name = name;
        RecommendedByDefault = recommendedByDefault;
        _keyPath64 = $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\MyComputer\NameSpace\{guid}";
        _keyPath32 = $@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Explorer\MyComputer\NameSpace\{guid}";
    }

    public Task<bool> IsAppliedAsync()
    {
        using var key = Registry.LocalMachine.OpenSubKey(_keyPath64);
        return Task.FromResult(key == null);
    }

    public Task ApplyAsync(CancellationToken ct = default)
    {
        Registry.LocalMachine.DeleteSubKeyTree(_keyPath64, throwOnMissingSubKey: false);
        Registry.LocalMachine.DeleteSubKeyTree(_keyPath32, throwOnMissingSubKey: false);
        return Task.CompletedTask;
    }

    public Task RevertAsync(CancellationToken ct = default)
    {
        using (var key = Registry.LocalMachine.CreateSubKey(_keyPath64, writable: true))
            key.SetValue(string.Empty, Name, RegistryValueKind.String);
        using (var key = Registry.LocalMachine.CreateSubKey(_keyPath32, writable: true))
            key.SetValue(string.Empty, Name, RegistryValueKind.String);
        return Task.CompletedTask;
    }
}
