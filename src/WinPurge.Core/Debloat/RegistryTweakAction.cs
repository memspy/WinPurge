using Microsoft.Win32;
using WinPurge.Core.Localization;

namespace WinPurge.Core.Debloat;

public sealed class RegistryTweakAction : IDebloatAction
{
    private readonly RegistryTweakSpec[] _specs;
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    public string Id { get; }
    public string Name => LocalizationManager.T(_nameKey);
    public string Description => LocalizationManager.T(_descriptionKey);
    public DebloatCategory Category { get; }
    public bool RequiresAdmin { get; }
    public bool IsReversible => true;
    public bool RecommendedByDefault { get; }

    public RegistryTweakAction(string id, string nameKey, string descriptionKey, DebloatCategory category,
        bool requiresAdmin, bool recommendedByDefault, params RegistryTweakSpec[] specs)
    {
        Id = id;
        _nameKey = nameKey;
        _descriptionKey = descriptionKey;
        Category = category;
        RequiresAdmin = requiresAdmin;
        RecommendedByDefault = recommendedByDefault;
        _specs = specs;
    }

    public Task<bool> IsAppliedAsync()
    {
        foreach (var spec in _specs)
        {
            using var key = OpenBase(spec.Hive).OpenSubKey(spec.SubKey);
            var current = key?.GetValue(spec.ValueName);
            if (!Equals(current, spec.OnValue)) return Task.FromResult(false);
        }
        return Task.FromResult(true);
    }

    public Task ApplyAsync(CancellationToken ct = default)
    {
        foreach (var spec in _specs)
        {
            using var key = OpenBase(spec.Hive).CreateSubKey(spec.SubKey, writable: true);
            key.SetValue(spec.ValueName, spec.OnValue, spec.ValueKind);
        }
        return Task.CompletedTask;
    }

    public Task RevertAsync(CancellationToken ct = default)
    {
        foreach (var spec in _specs)
        {
            using var key = OpenBase(spec.Hive).OpenSubKey(spec.SubKey, writable: true);
            if (key == null) continue;

            if (spec.OffValue is null)
                key.DeleteValue(spec.ValueName, throwOnMissingValue: false);
            else
                key.SetValue(spec.ValueName, spec.OffValue, spec.ValueKind);
        }
        return Task.CompletedTask;
    }

    private static RegistryKey OpenBase(RegistryHiveKind hive) => hive switch
    {
        RegistryHiveKind.CurrentUser => Registry.CurrentUser,
        _ => Registry.LocalMachine
    };
}
