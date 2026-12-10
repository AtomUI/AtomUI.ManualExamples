using System.Runtime.Versioning;
using AtomUI.Fonts.AlibabaSans;
using Avalonia;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]

namespace AtomUI.ManualExamples.Controls.Button.Basic;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        await AppBuilder.Configure<App>()
            .WithFontAlibabaSans()
            .LogToTrace()
            .StartBrowserAppAsync("out");
    }
}

