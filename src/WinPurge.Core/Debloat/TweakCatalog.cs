using Microsoft.Win32;

namespace WinPurge.Core.Debloat;

public static class TweakCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new RegistryTweakAction(
            "explorer-show-extensions", "Показывать расширения файлов",
            "В Проводнике будут видны расширения у всех файлов",
            DebloatCategory.Explorer, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "HideFileExt", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "explorer-show-hidden", "Показывать скрытые файлы",
            "Отображает скрытые файлы и папки в Проводнике",
            DebloatCategory.Explorer, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "Hidden", RegistryValueKind.DWord, 1, 2)),

        new RegistryTweakAction(
            "explorer-launch-to-this-pc", "Открывать Проводник на \"Этот компьютер\"",
            "Вместо Быстрого доступа Проводник будет открываться на \"Этот компьютер\"",
            DebloatCategory.Explorer, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "LaunchTo", RegistryValueKind.DWord, 1, 2)),

        new RegistryTweakAction(
            "explorer-track-docs", "Не запоминать недавние файлы",
            "Отключает список недавних документов в меню Пуск и Проводнике",
            DebloatCategory.Explorer, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "Start_TrackDocs", RegistryValueKind.DWord, 0, 1)),

        new ClassicContextMenuAction(),
        new RemoveThisPcFolderAction(
            "explorer-remove-3d-objects", "Убрать \"3D-объекты\" из \"Этот компьютер\"",
            "{0DB7E03F-FC2A-4207-8B92-73D0B5C7F1CD}", recommendedByDefault: true),

        new RegistryTweakAction(
            "privacy-cortana", "Отключить Cortana",
            "Запрещает Cortana работать в фоне и в поиске",
            DebloatCategory.Privacy, true, true,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\Windows Search",
                "AllowCortana", RegistryValueKind.DWord, 0, null)),

        new RegistryTweakAction(
            "privacy-bing-search", "Отключить Bing в поиске Пуск",
            "Поиск через меню Пуск будет искать только по файлам на компьютере",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "BingSearchEnabled", RegistryValueKind.DWord, 0, 1),
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "CortanaConsent", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "privacy-copilot", "Отключить Copilot",
            "Убирает Copilot из системы",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Policies\Microsoft\Windows\WindowsCopilot",
                "TurnOffWindowsCopilot", RegistryValueKind.DWord, 1, null)),

        new RegistryTweakAction(
            "privacy-recall", "Отключить Recall",
            "Отключает анализ экрана функцией Recall (Windows 11 24H2+)",
            DebloatCategory.Privacy, true, true,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI",
                "DisableAIDataAnalysis", RegistryValueKind.DWord, 1, null)),

        new RegistryTweakAction(
            "privacy-advertising-id", "Отключить рекламный ID",
            "Приложения не смогут использовать рекламный идентификатор для персонализации",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo",
                "Enabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "privacy-tailored-experiences", "Отключить персонализированные советы",
            "Запрещает использовать диагностические данные для рекомендаций в Windows",
            DebloatCategory.Privacy, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Privacy",
                "TailoredExperiencesWithDiagnosticDataEnabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "privacy-activity-feed", "Отключить журнал действий",
            "Запрещает публикацию и синхронизацию истории действий (Activity Feed)",
            DebloatCategory.Privacy, true, true,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\System",
                "PublishUserActivities", RegistryValueKind.DWord, 0, null),
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\System",
                "UploadUserActivities", RegistryValueKind.DWord, 0, null)),

        new RegistryTweakAction(
            "start-suggestions", "Убрать рекламу и советы из меню Пуск",
            "Отключает предложения приложений и подсказки в меню Пуск",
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
            "system-lockscreen-tips", "Убрать советы на экране блокировки",
            "Отключает рекламные факты и подсказки Windows Spotlight на экране блокировки",
            DebloatCategory.System, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "RotatingLockScreenOverlayEnabled", RegistryValueKind.DWord, 0, 1),
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                "SubscribedContent-338387Enabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-align-left", "Выровнять панель задач по левому краю",
            "Классическое расположение значков, как в Windows 10",
            DebloatCategory.Taskbar, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarAl", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-search", "Скрыть значок поиска",
            "Убирает поле/значок поиска с панели задач",
            DebloatCategory.Taskbar, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "SearchboxTaskbarMode", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-task-view", "Скрыть кнопку Представление задач",
            "Убирает кнопку Task View с панели задач",
            DebloatCategory.Taskbar, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "ShowTaskViewButton", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-widgets", "Скрыть значок Виджетов",
            "Убирает кнопку Виджетов с панели задач",
            DebloatCategory.Taskbar, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarDa", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "taskbar-hide-chat", "Скрыть значок Чата",
            "Убирает значок чата/Teams с панели задач",
            DebloatCategory.Taskbar, false, true,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarMn", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "system-fast-startup", "Отключить быстрый запуск",
            "Полное выключение вместо гибридного сна",
            DebloatCategory.System, true, false,
            new RegistryTweakSpec(RegistryHiveKind.LocalMachine,
                @"SYSTEM\CurrentControlSet\Control\Session Manager\Power",
                "HiberbootEnabled", RegistryValueKind.DWord, 0, 1)),

        new RegistryTweakAction(
            "system-game-dvr", "Отключить Game Bar / запись игр",
            "Отключает фоновую запись Xbox Game Bar (Game DVR)",
            DebloatCategory.System, false, false,
            new RegistryTweakSpec(RegistryHiveKind.CurrentUser,
                @"System\GameConfigStore",
                "GameDVR_Enabled", RegistryValueKind.DWord, 0, 1)),
    };
}
