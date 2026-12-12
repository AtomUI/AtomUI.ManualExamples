using System.Runtime.Versioning;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Media;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.ThemingAndLocalization.Localization;

internal static class Program
{
    public static Task Main() => AppBuilder.Configure<App>()
        .WithFontAlibabaSans()
        .WithFontAlibabaPuHuiTi()
        .With(new FontManagerOptions
        {
            DefaultFamilyName = AlibabaSansFontConstants.FontFamily,
            FontFallbacks =
            [
                new FontFallback
                {
                    FontFamily = new FontFamily(AlibabaPuHuiTiFontConstants.FontFamily),
                    UnicodeRange = UnicodeRange.Parse("U+4E00-9FFF")
                }
            ]
        })
        .UseAtomUI(builder =>
        {
            builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
            builder.UseLanguages(LanguageTags.EnUS,
                [LanguageTags.EnUS, LanguageTags.EnGB, LanguageTag.Parse("en-IN"), LanguageTags.ZhCN]);
            builder.UseDesktopControls();
            builder.UseAntDesign(language => language.AddDesktopControls());
            builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
        })
        .LogToTrace()
        .StartBrowserAppAsync("out");
}
