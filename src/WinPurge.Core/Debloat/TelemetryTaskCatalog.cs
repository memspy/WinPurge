namespace WinPurge.Core.Debloat;

public static class TelemetryTaskCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new ScheduledTaskAction(@"\Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser", "task.compat-appraiser"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Application Experience\ProgramDataUpdater", "task.program-data-updater"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Autochk\Proxy", "task.autochk-proxy"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Customer Experience Improvement Program\Consolidator", "task.ceip-consolidator"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Customer Experience Improvement Program\UsbCeip", "task.ceip-usb"),
        new ScheduledTaskAction(@"\Microsoft\Windows\DiskDiagnostic\Microsoft-Windows-DiskDiagnosticDataCollector", "task.disk-diagnostic"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Feedback\Siuf\DmClient", "task.feedback-dmclient"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Feedback\Siuf\DmClientOnScenarioDownload", "task.feedback-dmclient-scenario"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Windows Error Reporting\QueueReporting", "task.wer-queue"),
    };
}
