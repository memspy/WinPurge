namespace WinPurge.Core.Debloat;

public static class BloatwareCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new AppxPackageAction("Microsoft.549981C3F5F10", "app.cortana"),
        new AppxPackageAction("Microsoft.BingNews", "app.bing-news"),
        new AppxPackageAction("Microsoft.BingWeather", "app.bing-weather"),
        new AppxPackageAction("Microsoft.GetHelp", "app.get-help"),
        new AppxPackageAction("Microsoft.Getstarted", "app.getstarted"),
        new AppxPackageAction("Microsoft.MicrosoftOfficeHub", "app.office-hub"),
        new AppxPackageAction("Microsoft.MicrosoftSolitaireCollection", "app.solitaire"),
        new AppxPackageAction("Microsoft.MixedReality.Portal", "app.mixed-reality"),
        new AppxPackageAction("Microsoft.People", "app.people"),
        new AppxPackageAction("Microsoft.PowerAutomateDesktop", "app.power-automate"),
        new AppxPackageAction("Microsoft.Todos", "app.todos"),
        new AppxPackageAction("Microsoft.WindowsFeedbackHub", "app.feedback-hub"),
        new AppxPackageAction("Microsoft.WindowsMaps", "app.maps"),
        new AppxPackageAction("Microsoft.Xbox.TCUI", "app.xbox-tcui"),
        new AppxPackageAction("Microsoft.XboxGameOverlay", "app.xbox-game-overlay"),
        new AppxPackageAction("Microsoft.XboxGamingOverlay", "app.xbox-gaming-overlay"),
        new AppxPackageAction("Microsoft.XboxIdentityProvider", "app.xbox-identity"),
        new AppxPackageAction("Microsoft.XboxSpeechToTextOverlay", "app.xbox-speech"),
        new AppxPackageAction("Microsoft.YourPhone", "app.your-phone"),
        new AppxPackageAction("Microsoft.ZuneMusic", "app.zune-music"),
        new AppxPackageAction("Microsoft.ZuneVideo", "app.zune-video"),
        new AppxPackageAction("MicrosoftTeams", "app.teams-personal"),
        new AppxPackageAction("Clipchamp.Clipchamp", "app.clipchamp"),
        new AppxPackageAction("Microsoft.SkypeApp", "app.skype"),
        new AppxPackageAction("Microsoft.GamingApp", "app.xbox-app", recommendedByDefault: false),
    };
}
