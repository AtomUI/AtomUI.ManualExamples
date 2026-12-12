using System.Runtime.Versioning;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Desktop.Controls.Themes.Shadcn;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Media;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.ThemingAndLocalization.ScopedTheme;

internal static class Program
{
    internal static ThemeSelection Brand(string color) => ThemeSelection.Of<AntDesignLanguage>()
        .WithoutTheme()
        .WithAppearance(ThemeAppearance.Light)
        .WithDensity(DesignDensity.Default)
        .WithSeed(nameof(DesignToken.ColorPrimary), color);

    public static Task Main() => AppBuilder.Configure<App>()
        .WithFontAlibabaSans()
        .With(new FontManagerOptions { DefaultFamilyName = AlibabaSansFontConstants.FontFamily })
        .UseAtomUI(builder =>
        {
            builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
            builder.UseDesktopControls();
            builder.UseAntDesign(language => language.AddDesktopControls());
            builder.UseShadcn(language => language.AddDesktopControls());
            builder.WithInitialTheme(Brand("#2458D3"));
        })
        .LogToTrace()
        .StartBrowserAppAsync("out");
}
