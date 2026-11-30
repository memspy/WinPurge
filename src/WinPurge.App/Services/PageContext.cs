using System.Windows;

namespace WinPurge.App.Services;

public static class PageContext
{
    public static void Bind(FrameworkElement page, object viewModel)
    {
        page.DataContext = viewModel;
        page.DataContextChanged += (_, e) =>
        {
            if (e.NewValue is null) page.DataContext = viewModel;
        };
    }
}
