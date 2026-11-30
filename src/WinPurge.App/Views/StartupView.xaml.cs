using System.Windows.Controls;
using WinPurge.App.Services;
using WinPurge.App.ViewModels;

namespace WinPurge.App.Views;

public partial class StartupView : Page
{
    public StartupView(StartupViewModel viewModel)
    {
        InitializeComponent();
        PageContext.Bind(this, viewModel);
    }
}
