using Wpf.Ui.Abstractions;

namespace WinPurge.App.Services;

public sealed class ViewProvider : INavigationViewPageProvider
{
    private readonly Dictionary<Type, object> _pages = new();

    public ViewProvider Add(Type pageType, object page)
    {
        _pages[pageType] = page;
        return this;
    }

    public object? GetPage(Type pageType) => _pages.GetValueOrDefault(pageType);
}
