using AtomUI.Controls;
using AtomUI.Fonts.AlibabaSans;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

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

        // A parcel drawn in local coordinates. No file access or remote image is needed.
        var parcel = new DrawingImage
        {
            Drawing = new GeometryDrawing
            {
                Geometry = Geometry.Parse("M2,8 L16,1 L30,8 V24 L16,31 L2,24 Z M2,8 L16,15 L30,8 M16,15 V31 M9,4.5 L23,11.5 V18"),
                Pen = new Pen(Brushes.DodgerBlue, 2)
            }
        };
        Watermark.SetGlyph(Stamped, new ImageGlyph
        {
            Source = parcel, Height = 30, Rotate = -20, Opacity = 0.48
        });
    }

    private void ResizeRegion(object? sender, RoutedEventArgs e)
    {
        Regions.Width = Regions.Width == 576 ? 416 : 576;
    }
}
