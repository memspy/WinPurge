using FluentAvalonia.UI.Controls;
using WinPurge.Core.Localization;

namespace WinPurge.App.Services;

public static class ConfirmationDialog
{
    public static async Task<bool> ShowAsync(string title, string message)
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            PrimaryButtonText = LocalizationManager.T("common.button.continue"),
            CloseButtonText = LocalizationManager.T("common.button.cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }
}
