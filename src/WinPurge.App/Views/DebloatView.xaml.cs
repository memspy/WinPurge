using System.Windows;
using System.Windows.Controls;
using WinPurge.App.Services;
using WinPurge.App.ViewModels;

namespace WinPurge.App.Views;

public partial class DebloatView : Page
{
    private readonly DebloatViewModel _viewModel;

    public DebloatView(DebloatViewModel viewModel)
    {
        _viewModel = viewModel;
        InitializeComponent();
        PageContext.Bind(this, viewModel);
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => _ = _viewModel.EnsureCheckedAsync();
}
