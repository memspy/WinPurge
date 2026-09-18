using Microsoft.Win32;

namespace WinPurge.Core.Debloat;

public static class TweakCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new RegistryTweakAction(
            "explorer-show-extensions", "tweak.explorer-show-extensions.name", "tweak.explorer-show-extensions.description",
            DebloatCategory.Explorer, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "HideFileExt", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "explorer-show-hidden", "tweak.explorer-show-hidden.name", "tweak.explorer-show-hidden.description",
            DebloatCategory.Explorer, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "Hidden", RegistryValueKind.DWord, 1, 2)),

        new RegistryTweakAction(
            "explorer-launch-to-this-pc", "tweak.explorer-launch-to-this-pc.name", "tweak.explorer-launch-to-this-pc.description",
            DebloatCategory.Explorer, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "LaunchTo", RegistryValueKind.DWord, 1, 2)),

        new RegistryTweakAction(
            "explorer-track-docs", "tweak.explorer-track-docs.name", "tweak.explorer-track-docs.description",
            DebloatCategory.Explorer, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "Start_TrackDocs", RegistryValueKind.DWord, 0, 1)),

        new ClassicContextMenuAction(),
        new RemoveThisPcFolderAction(
            "explorer-remove-3d-objects", "tweak.explorer-remove-3d-objects.name",
            "{0DB7E03F-FC2A-4207-8B92-73D0B5C7F1CD}", recommendedByDefault: true),

        new RegistryTweakAction(
            "privacy-cortana", "tweak.privacy-cortana.name", "tweak.privacy-cortana.description",
            DebloatCategory.Privacy, true, true,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\Windows Search",
                "AllowCortana", RegistryValueKind.DWord, 0, null)),

        new RegistryTweakAction(
            "privacy-bing-search", "tweak.privacy-bing-search.name", "tweak.privacy-bing-search.description",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "BingSearchEnabled", RegistryValueKind.DWord, 0, 1),
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "CortanaConsent", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "privacy-copilot", "tweak.privacy-copilot.name", "tweak.privacy-copilot.description",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Policies\Microsoft\Windows\WindowsCopilot",
                "TurnOffWindowsCopilot", RegistryValueKind.DWord, 1, null)),

        new RegistryTweakAction(
            "privacy-recall", "tweak.privacy-recall.name", "tweak.privacy-recall.description",
            DebloatCategory.Privacy, true, true,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI",
                "DisableAIDataAnalysis", RegistryValueKind.DWord, 1, null)),

        new RegistryTweakAction(
            "privacy-advertising-id", "tweak.privacy-advertising-id.name", "tweak.privacy-advertising-id.description",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo",
                "Enabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "privacy-tailored-experiences", "tweak.privacy-tailored-experiences.name", "tweak.privacy-tailored-experiences.description",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Privacy",
                "TailoredExperiencesWithDiagnosticDataEnabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "privacy-activity-feed", "tweak.privacy-activity-feed.name", "tweak.privacy-activity-feed.description",
            DebloatCategory.Privacy, true, true,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\System",
                "PublishUserActivities", RegistryValueKind.DWord, 0, null),
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\System",
                "UploadUserActivities", RegistryValueKind.DWord, 0, null)),

        new RegistryTweakAction(
            "start-suggestions", "tweak.start-suggestions.name", "tweak.start-suggestions.description",
            DebloatCategory.StartMenu, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "SubscribedContent-338388Enabled", RegistryValueKind.DWord, 0, 1),
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "SystemPaneSuggestionsEnabled", RegistryValueKind.DWord, 0, 1),
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "SilentInstalledAppsEnabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "system-lockscreen-tips", "tweak.system-lockscreen-tips.name", "tweak.system-lockscreen-tips.description",
            DebloatCategory.System, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "RotatingLockScreenOverlayEnabled", RegistryValueKind.DWord, 0, 1),
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "SubscribedContent-338387Enabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-align-left", "tweak.taskbar-align-left.name", "tweak.taskbar-align-left.description",
            DebloatCategory.Taskbar, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarAl", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-search", "tweak.taskbar-hide-search.name", "tweak.taskbar-hide-search.description",
            DebloatCategory.Taskbar, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "SearchboxTaskbarMode", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-task-view", "tweak.taskbar-hide-task-view.name", "tweak.taskbar-hide-task-view.description",
            DebloatCategory.Taskbar, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "ShowTaskViewButton", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-widgets", "tweak.taskbar-hide-widgets.name", "tweak.taskbar-hide-widgets.description",
            DebloatCategory.Taskbar, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarDa", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-chat", "tweak.taskbar-hide-chat.name", "tweak.taskbar-hide-chat.description",
            DebloatCategory.Taskbar, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarMn", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "system-fast-startup", "tweak.system-fast-startup.name", "tweak.system-fast-startup.description",
            DebloatCategory.System, true, false,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SYSTEM\CurrentControlSet\Control\Session Manager\Power",
                "HiberbootEnabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "system-game-dvr", "tweak.system-game-dvr.name", "tweak.system-game-dvr.description",
            DebloatCategory.System, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"System\GameConfigStore",
                "GameDVR_Enabled", RegistryValueKind.DWord, 0, 1)),
    };
}
