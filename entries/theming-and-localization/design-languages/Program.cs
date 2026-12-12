using System.Runtime.Versioning;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Desktop.Controls.Themes.PrimeNG;
using AtomUI.Desktop.Controls.Themes.Shadcn;
using AtomUI.Fonts.AlibabaSans;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Media;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.ThemingAndLocalization.DesignLanguages;

internal static class Program
{
    internal static bool FollowsSystemAtStartup { get; private set; }

    public static Task Main() => AppBuilder.Configure<App>()
        .WithFontAlibabaSans()
        .With(new FontManagerOptions { DefaultFamilyName = AlibabaSansFontConstants.FontFamily })
        .UseAtomUI(builder =>
        {
            builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
            builder.UseDesktopControls();
            builder.UseAntDesign(language => language.AddDesktopControls());
            builder.UsePrimeNG(language => language.AddDesktopControls());
            builder.UseShadcn(language => language.AddDesktopControls());
            var initial = ThemePreference.Read() ?? ThemePreference.Initial;
            FollowsSystemAtStartup = initial.FollowSystem;
            builder.WithInitialTheme(initial);
        })
        .LogToTrace()
        .StartBrowserAppAsync("out");
}
