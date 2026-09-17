using Microsoft.Win32;

namespace WinPurge.Core.Startup;

public sealed class StartupManager
{
    private const string BackupRoot = @"Software\WinPurge\DisabledStartup";

    private static readonly (bool IsLocalMachine, string Path, StartupScope Scope)[] RunLocations =
    {
        (false, @"Software\Microsoft\Windows\CurrentVersion\Run", StartupScope.CurrentUser),
        (true, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", StartupScope.AllUsers),
        (true, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", StartupScope.AllUsers),
    };

    public Task<List<StartupItem>> GetItemsAsync()
    {
        var items = new List<StartupItem>();

        foreach (var (isLocalMachine, path, scope) in RunLocations)
        {
            using var key = OpenHive(isLocalMachine).OpenSubKey(path);
            if (key == null) continue;

            foreach (var name in key.GetValueNames())
            {
                if (string.IsNullOrEmpty(name)) continue;
                items.Add(new StartupItem
                {
                    Name = name,
                    Command = key.GetValue(name)?.ToString() ?? string.Empty,
                    Source = StartupSource.RegistryRun,
                    Scope = scope,
                    IsEnabled = true,
                    RegistryPath = path,
                    IsLocalMachineHive = isLocalMachine
                });
            }
        }

        items.AddRange(GetDisabledRegistryItems());

        foreach (var scope in new[] { StartupScope.CurrentUser, StartupScope.AllUsers })
        {
            var folder = GetStartupFolderPath(scope);
            AddFolderItems(items, folder, scope, isEnabled: true);
            AddFolderItems(items, Path.Combine(folder, "Disabled"), scope, isEnabled: false);
        }

        return Task.FromResult(items);
    }

    public Task DisableAsync(StartupItem item)
    {
        if (item.Source == StartupSource.StartupFolder)
            MoveStartupFile(item.Command, toDisabled: true);
        else
        {
            var command = ReadAndDeleteRunValue(item);
            SaveBackup(item, command ?? item.Command);
        }
        return Task.CompletedTask;
    }

    public Task EnableAsync(StartupItem item)
    {
        if (item.Source == StartupSource.StartupFolder)
            MoveStartupFile(item.Command, toDisabled: false);
        else
        {
            var command = LoadBackup(item) ?? item.Command;
            WriteRunValue(item, command);
            DeleteBackup(item);
        }
        return Task.CompletedTask;
    }

    public Task RemoveAsync(StartupItem item)
    {
        if (item.Source == StartupSource.StartupFolder)
        {
            if (File.Exists(item.Command)) File.Delete(item.Command);
        }
        else
        {
            ReadAndDeleteRunValue(item);
            DeleteBackup(item);
        }
        return Task.CompletedTask;
    }

    private static RegistryKey OpenHive(bool isLocalMachine) => isLocalMachine ? Registry.LocalMachine : Registry.CurrentUser;

    private static string GetStartupFolderPath(StartupScope scope) => scope == StartupScope.CurrentUser
        ? Environment.ExpandEnvironmentVariables(@"%AppData%\Microsoft\Windows\Start Menu\Programs\StartUp")
        : Environment.ExpandEnvironmentVariables(@"%ProgramData%\Microsoft\Windows\Start Menu\Programs\StartUp");

    private static void AddFolderItems(List<StartupItem> items, string folder, StartupScope scope, bool isEnabled)
    {
        if (!Directory.Exists(folder)) return;

        foreach (var file in Directory.EnumerateFiles(folder))
        {
            items.Add(new StartupItem
            {
                Name = Path.GetFileNameWithoutExtension(file),
                Command = file,
                Source = StartupSource.StartupFolder,
                Scope = scope,
                IsEnabled = isEnabled
            });
        }
    }

    private static void MoveStartupFile(string filePath, bool toDisabled)
    {
        var currentFolder = Path.GetDirectoryName(filePath)!;
        var fileName = Path.GetFileName(filePath);

        string targetFolder;
        if (toDisabled)
        {
            targetFolder = Path.Combine(currentFolder, "Disabled");
            Directory.CreateDirectory(targetFolder);
        }
        else
        {
            targetFolder = Path.GetDirectoryName(currentFolder)!;
        }

        File.Move(filePath, Path.Combine(targetFolder, fileName), overwrite: true);
    }

    private static string? ReadAndDeleteRunValue(StartupItem item)
    {
        using var key = OpenHive(item.IsLocalMachineHive).OpenSubKey(item.RegistryPath!, writable: true);
        if (key == null) return null;

        var value = key.GetValue(item.Name)?.ToString();
        key.DeleteValue(item.Name, throwOnMissingValue: false);
        return value;
    }

    private static void WriteRunValue(StartupItem item, string command)
    {
        using var key = OpenHive(item.IsLocalMachineHive).CreateSubKey(item.RegistryPath!, writable: true);
        key.SetValue(item.Name, command, RegistryValueKind.String);
    }

    private static string BackupKeyPath(StartupItem item) =>
        $@"{BackupRoot}\{(item.IsLocalMachineHive ? "hklm" : "hkcu")}\{item.RegistryPath!.Replace('\\', '_')}";

    private static void SaveBackup(StartupItem item, string command)
    {
        using var key = Registry.CurrentUser.CreateSubKey(BackupKeyPath(item), writable: true);
        key.SetValue(item.Name, command, RegistryValueKind.String);
    }

    private static string? LoadBackup(StartupItem item)
    {
        using var key = Registry.CurrentUser.OpenSubKey(BackupKeyPath(item));
        return key?.GetValue(item.Name)?.ToString();
    }

    private static void DeleteBackup(StartupItem item)
    {
        using var key = Registry.CurrentUser.OpenSubKey(BackupKeyPath(item), writable: true);
        key?.DeleteValue(item.Name, throwOnMissingValue: false);
    }

    private IEnumerable<StartupItem> GetDisabledRegistryItems()
    {
        using var root = Registry.CurrentUser.OpenSubKey(BackupRoot);
        if (root == null) yield break;

        foreach (var hiveGroup in root.GetSubKeyNames())
        {
            var isLocalMachine = hiveGroup == "hklm";
            using var hiveKey = root.OpenSubKey(hiveGroup);
            if (hiveKey == null) continue;

            foreach (var pathGroup in hiveKey.GetSubKeyNames())
            {
                using var subKey = hiveKey.OpenSubKey(pathGroup);
                if (subKey == null) continue;

                var registryPath = pathGroup.Replace('_', '\\');
                var scope = isLocalMachine ? StartupScope.AllUsers : StartupScope.CurrentUser;

                foreach (var name in subKey.GetValueNames())
                {
                    yield return new StartupItem
                    {
                        Name = name,
                        Command = subKey.GetValue(name)?.ToString() ?? string.Empty,
                        Source = StartupSource.RegistryRun,
                        Scope = scope,
                        IsEnabled = false,
                        RegistryPath = registryPath,
                        IsLocalMachineHive = isLocalMachine
                    };
                }
            }
        }
    }
}
