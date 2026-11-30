using Wpf.Ui.Controls;
using WinPurge.Core.Localization;

namespace WinPurge.App.Services;

public static class ConfirmationDialog
{
    public static async Task<bool> ShowAsync(string title, string message)
    {
        var dialog = new MessageBox
        {
            Title = title,
            Content = message,
            PrimaryButtonText = LocalizationManager.T("common.button.continue"),
            CloseButtonText = LocalizationManager.T("common.button.cancel"),
            Owner = System.Windows.Application.Current?.MainWindow
        };

        var result = await dialog.ShowDialogAsync();
        return result == MessageBoxResult.Primary;
    }
}
