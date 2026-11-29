using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Localization;

namespace WinPurge.App.ViewModels;

public abstract partial class PageViewModelBase : ObservableObject
{
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _isProgressIndeterminate;
    [ObservableProperty] private double _progress;
    [ObservableProperty] private string _statusMessage = string.Empty;

    protected abstract string TitleKey { get; }

    public string PageTitle => LocalizationManager.T(TitleKey);

    protected PageViewModelBase()
    {
        LocalizationManager.LanguageChanged += HandleLocalizationChanged;
    }

    private void HandleLocalizationChanged() => OnLocalizationChanged();

    protected virtual void OnLocalizationChanged() => OnPropertyChanged((string?)null);

    protected void BeginBusy(string message, bool indeterminate = false)
    {
        StatusMessage = message;
        Progress = 0;
        IsProgressIndeterminate = indeterminate;
        IsBusy = true;
    }

    protected void EndBusy()
    {
        IsBusy = false;
        IsProgressIndeterminate = false;
    }

    protected static string T(string key) => LocalizationManager.T(key);

    protected static string T(string key, params object[] args) =>
        string.Format(LocalizationManager.T(key), args);
}
