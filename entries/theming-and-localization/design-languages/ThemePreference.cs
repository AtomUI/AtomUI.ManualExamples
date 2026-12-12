using System.Runtime.InteropServices.JavaScript;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Languages;

namespace AtomUI.ManualExamples.ThemingAndLocalization.DesignLanguages;

internal static partial class ThemePreference
{
    private static string? _pagePreference;

    public static ThemeSelection Initial { get; } = ThemeSelection.Of<AntDesignLanguage>()
        .WithoutTheme()
        .WithAppearance(ThemeAppearance.Light)
        .WithDensity(DesignDensity.Default);

    public static ThemeSelection? Read()
    {
        var fields = (_pagePreference ?? ReadStorage())?.Split('|');
        if (fields is not [var language, var theme, var appearance, var density] ||
            language is not ("AntDesign" or "Shadcn" or "PrimeNG") ||
            (theme.Length > 0 && (language != "AntDesign" || theme != AntDesignThemes.DaybreakBlue)) ||
            appearance is not ("Light" or "Dark" or "System") ||
            density is not ("Default" or "Compact"))
        {
            return null;
        }

        var selection = ThemeSelection.Of(language).WithoutTheme()
            .WithDensity(density == "Compact" ? DesignDensity.Compact : DesignDensity.Default);
        if (theme.Length > 0)
        {
            selection = selection.WithTheme(theme);
        }

        return appearance == "System"
            ? selection.FollowSystemAppearance()
            : selection.WithAppearance(appearance == "Dark" ? ThemeAppearance.Dark : ThemeAppearance.Light);
    }

    public static bool Write(ThemeSelection selection)
    {
        var appearance = selection.FollowSystem ? "System" : selection.Appearance?.ToString() ?? "Light";
        _pagePreference = string.Join('|', selection.Language, selection.ThemeId ?? "", appearance,
            selection.Density?.Id ?? DesignDensity.Default.Id);
        return WriteStorage(_pagePreference);
    }

    [JSImport("globalThis.atomUiManualDesignLanguages.read")]
    private static partial string? ReadStorage();

    [JSImport("globalThis.atomUiManualDesignLanguages.write")]
    private static partial bool WriteStorage(string value);
}
