using System.Globalization;

namespace WinPurge.Core.Localization;

public static class LocalizationManager
{
    public static AppLanguage Current { get; private set; } = AppLanguage.English;

    public static event Action? LanguageChanged;

    public static void SetLanguage(AppLanguage language)
    {
        if (Current == language) return;
        Current = language;
        LanguageChanged?.Invoke();
    }

    public static string T(string key)
    {
        if (Translations.Data.TryGetValue(Current, out var dict) && dict.TryGetValue(key, out var value))
            return value;

        return Translations.Data[AppLanguage.English].GetValueOrDefault(key, key);
    }

    public static AppLanguage DetectSystemLanguage()
    {
        var code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
        return code switch
        {
            "ru" => AppLanguage.Russian,
            "zh" => AppLanguage.Chinese,
            "es" => AppLanguage.Spanish,
            "fr" => AppLanguage.French,
            "de" => AppLanguage.German,
            _ => AppLanguage.English
        };
    }
}
