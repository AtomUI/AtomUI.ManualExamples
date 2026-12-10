using System.Runtime.Versioning;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Desktop.Controls.Themes.Shadcn;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.Controls.Button.SaveCommand;

internal static class Program
{
    public static Task Main() => AppBuilder.Configure<App>()
        .WithFontAlibabaSans()
        .UseAtomUI(builder =>
        {
            builder.WithDefaultFontFamily("fonts:AlibabaSans#Alibaba Sans, $Default");
            builder.UseDesktopControls();
            builder.UseAntDesign(language => language.AddDesktopControls());
            builder.UseShadcn(language => language.AddDesktopControls());
            builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
        })
        .LogToTrace()
        .StartBrowserAppAsync("out");
}
