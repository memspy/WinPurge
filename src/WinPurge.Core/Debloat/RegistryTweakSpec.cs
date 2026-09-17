using Microsoft.Win32;

namespace WinPurge.Core.Debloat;

public enum RegistryHiveKind { CurrentUser, LocalMachine }

public sealed record RegistryTweakSpec(
    RegistryHiveKind Hive,
    string SubKey,
    string ValueName,
    RegistryValueKind ValueKind,
    object OnValue,
    object? OffValue);
