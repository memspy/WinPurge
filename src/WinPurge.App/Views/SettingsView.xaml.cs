using System.Windows.Controls;
using WinPurge.App.Services;
using WinPurge.App.ViewModels;

namespace WinPurge.App.Views;

public partial class SettingsView : Page
{
    public SettingsView(SettingsViewModel viewModel)
    {
        InitializeComponent();
        PageContext.Bind(this, viewModel);
    }
}
