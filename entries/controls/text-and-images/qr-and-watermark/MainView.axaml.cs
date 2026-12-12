using AtomUI.Controls;
using AtomUI.Fonts.AlibabaSans;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.TextAndImages.QrAndWatermark;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Watermark.SetGlyph(Draft, new TextGlyph
        {
            Text = "DRAFT",
            FontFamily = AlibabaSansFontConstants.FontFamily,
            Rotate = -20,
            Opacity = 0.23
        });
    }

    private void ResizeRegion(object? sender, RoutedEventArgs e)
    {
        Draft.Width = Draft.Width == 280 ? 420 : 280;
    }
}
