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

namespace AtomUI.ManualExamples.Controls.ColorSelection.ColorPickerView;

internal static class Program
{
    public static Task Main() => AppBuilder.Configure<App>()
        .WithFontAlibabaSans()
        .UseAtomUI(builder =>
        {
            builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
            builder.UseDesktopColorPicker();
            builder.UseAntDesign(language => language.AddDesktopColorPicker());
            builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().FollowSystemAppearance());
        })
        .LogToTrace()
        .StartBrowserAppAsync("out");
}
