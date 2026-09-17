namespace WinPurge.Core.Debloat;

public static class TelemetryTaskCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new ScheduledTaskAction(@"\Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser", "Compatibility Appraiser"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Application Experience\ProgramDataUpdater", "Program Data Updater"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Autochk\Proxy", "Autochk Proxy"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Customer Experience Improvement Program\Consolidator", "CEIP Consolidator"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Customer Experience Improvement Program\UsbCeip", "CEIP USB"),
        new ScheduledTaskAction(@"\Microsoft\Windows\DiskDiagnostic\Microsoft-Windows-DiskDiagnosticDataCollector", "Disk Diagnostic Collector"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Feedback\Siuf\DmClient", "Feedback DmClient"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Feedback\Siuf\DmClientOnScenarioDownload", "Feedback DmClient (Scenario)"),
        new ScheduledTaskAction(@"\Microsoft\Windows\Windows Error Reporting\QueueReporting", "Windows Error Reporting Queue"),
    };
}
