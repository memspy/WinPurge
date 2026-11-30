using System.Windows.Controls;
using WinPurge.App.Services;
using WinPurge.App.ViewModels;

namespace WinPurge.App.Views;

public partial class CleanupView : Page
{
    public CleanupView(CleanupViewModel viewModel)
    {
        InitializeComponent();
        PageContext.Bind(this, viewModel);
    }
}
