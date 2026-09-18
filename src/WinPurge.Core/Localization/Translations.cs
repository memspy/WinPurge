namespace WinPurge.Core.Localization;

public static partial class Translations
{
    public static readonly Dictionary<AppLanguage, Dictionary<string, string>> Data;

    static Translations()
    {
        Data = new()
        {
            [AppLanguage.English] = En,
            [AppLanguage.Russian] = Ru,
            [AppLanguage.Chinese] = Zh,
            [AppLanguage.Spanish] = Es,
            [AppLanguage.French] = Fr,
            [AppLanguage.German] = De,
        };
    }
}
