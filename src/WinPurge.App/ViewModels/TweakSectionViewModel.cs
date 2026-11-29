using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using WinPurge.Core.Localization;

namespace WinPurge.App.ViewModels;

public sealed class TweakSectionViewModel : ObservableObject
{
    private readonly string _titleKey;

    public string Title => LocalizationManager.T(_titleKey);
    public ObservableCollection<DebloatToggleItemViewModel> Items { get; }

    public TweakSectionViewModel(string titleKey, IEnumerable<DebloatToggleItemViewModel> items)
    {
        _titleKey = titleKey;
        Items = new ObservableCollection<DebloatToggleItemViewModel>(items);
    }

    public void RefreshLocalization()
    {
        OnPropertyChanged((string?)null);
        foreach (var item in Items) item.RefreshLocalization();
    }
}
