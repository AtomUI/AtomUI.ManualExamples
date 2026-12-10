using System.Runtime.Versioning;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Media;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.Controls.DateAndTime.Calendar;

internal static class Program
{
    public static Task Main() => AppBuilder.Configure<App>()
        .WithFontAlibabaSans()
        .WithFontAlibabaPuHuiTi()
        .With(new FontManagerOptions
        {
            FontFallbacks = [new FontFallback { FontFamily = AlibabaPuHuiTiFontConstants.FontFamily }]
        })
        .UseAtomUI(builder =>
        {
            builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
            builder.UseDesktopControls();
            builder.UseAntDesign(language => language.AddDesktopControls());
            builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().FollowSystemAppearance());
        })
        .LogToTrace()
        .StartBrowserAppAsync("out");
}
