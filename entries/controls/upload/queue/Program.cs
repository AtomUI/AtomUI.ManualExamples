using System.Runtime.Versioning;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.Controls.Upload.Queue;

internal static class Program
{
    public static Task Main() => AppBuilder.Configure<App>()
        .With(new BrowserPlatformOptions { PreferFileDialogPolyfill = true })
        .WithFontAlibabaSans()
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
