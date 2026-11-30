using System.Windows;
using WinPurge.Core.Settings;

namespace WinPurge.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _ = AppSettingsProvider.Current;
        new MainWindow().Show();
    }
}
