using Microsoft.Win32;
using WinPurge.Core.Localization;

namespace WinPurge.Core.Debloat;

public sealed class ClassicContextMenuAction : IDebloatAction
{
    private const string ClsidKey = @"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}";
    private const string InprocKey = ClsidKey + @"\InprocServer32";

    public string Id => "explorer-classic-context-menu";
    public string Name => LocalizationManager.T("tweak.explorer-classic-context-menu.name");
    public string Description => LocalizationManager.T("tweak.explorer-classic-context-menu.description");
    public DebloatCategory Category => DebloatCategory.Explorer;
    public bool RequiresAdmin => false;
    public bool IsReversible => true;
    public bool RecommendedByDefault => false;

    public Task<bool> IsAppliedAsync()
    {
        using var key = Registry.CurrentUser.OpenSubKey(InprocKey);
        return Task.FromResult(key != null);
    }

    public Task ApplyAsync(CancellationToken ct = default)
    {
        using var key = Registry.CurrentUser.CreateSubKey(InprocKey, writable: true);
        key.SetValue(string.Empty, string.Empty, RegistryValueKind.String);
        return Task.CompletedTask;
    }

    public Task RevertAsync(CancellationToken ct = default)
    {
        Registry.CurrentUser.DeleteSubKeyTree(ClsidKey, throwOnMissingSubKey: false);
        return Task.CompletedTask;
    }
}
