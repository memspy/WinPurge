namespace WinPurge.Core.Debloat;

public static class BloatwareCatalog
{
    public static IReadOnlyList<IDebloatAction> All { get; } = new List<IDebloatAction>
    {
        new AppxPackageAction("Microsoft.549981C3F5F10", "Cortana"),
        new AppxPackageAction("Microsoft.BingNews", "Новости"),
        new AppxPackageAction("Microsoft.BingWeather", "Погода"),
        new AppxPackageAction("Microsoft.GetHelp", "Получить справку"),
        new AppxPackageAction("Microsoft.Getstarted", "Советы"),
        new AppxPackageAction("Microsoft.MicrosoftOfficeHub", "Office"),
        new AppxPackageAction("Microsoft.MicrosoftSolitaireCollection", "Пасьянсы"),
        new AppxPackageAction("Microsoft.MixedReality.Portal", "Mixed Reality"),
        new AppxPackageAction("Microsoft.People", "Люди"),
        new AppxPackageAction("Microsoft.PowerAutomateDesktop", "Power Automate"),
        new AppxPackageAction("Microsoft.Todos", "To Do"),
        new AppxPackageAction("Microsoft.WindowsFeedbackHub", "Отзывы"),
        new AppxPackageAction("Microsoft.WindowsMaps", "Карты"),
        new AppxPackageAction("Microsoft.Xbox.TCUI", "Xbox TCUI"),
        new AppxPackageAction("Microsoft.XboxGameOverlay", "Xbox Game Overlay"),
        new AppxPackageAction("Microsoft.XboxGamingOverlay", "Xbox Gaming Overlay"),
        new AppxPackageAction("Microsoft.XboxIdentityProvider", "Xbox Identity Provider"),
        new AppxPackageAction("Microsoft.XboxSpeechToTextOverlay", "Xbox Speech To Text"),
        new AppxPackageAction("Microsoft.YourPhone", "Связь с телефоном"),
        new AppxPackageAction("Microsoft.ZuneMusic", "Проигрыватель Music"),
        new AppxPackageAction("Microsoft.ZuneVideo", "Кино и ТВ"),
        new AppxPackageAction("MicrosoftTeams", "Teams (личная версия)"),
        new AppxPackageAction("Clipchamp.Clipchamp", "Clipchamp"),
        new AppxPackageAction("Microsoft.SkypeApp", "Skype"),
        new AppxPackageAction("Microsoft.GamingApp", "Xbox App", recommendedByDefault: false),
    };
}
