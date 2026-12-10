using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.ManualExamples.Controls.ColorSelection.ColorPicker;

public sealed partial class MainView : UserControl
{
    private static readonly Color Blue = Color.Parse("#1677FF");
    private static readonly Color Teal = Color.Parse("#13C2C2");
    private static readonly Color Purple = Color.Parse("#722ED1");
    private static readonly Color Amber = Color.Parse("#FA8C16");

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        Solid.PaletteGroup = [new ColorPickerPalette("Brand colors", true, [Blue, Amber, Teal, Purple])];
        Gradient.PaletteGroup = [new ColorPickerPalette("Brand colors", true, [Blue, Amber, Teal, Purple])];
        Solid.ValueChanged += (_, _) => ShowValues();
        Gradient.GradientValueChanged += (_, _) => ShowValues();
        RestoreValues();
        Solid.IsTextVisible = true;
    }

    private void ToggleFormat(object? sender, RoutedEventArgs e)
    {
        Solid.Format = Solid.Format == ColorFormat.Hex ? ColorFormat.Rgba : ColorFormat.Hex;
    }

    private void ResetColors(object? sender, RoutedEventArgs e) => RestoreValues();

    private void RestoreValues()
    {
        Solid.Value = Blue;
        Gradient.Value = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = [new GradientStop(Blue, 0), new GradientStop(Teal, 0.5), new GradientStop(Purple, 1)],
        };
        ShowValues();
    }

    private void ShowValues()
    {
        SolidPreview.Background = Solid.Value is { } solid ? new SolidColorBrush(solid) : null;
        SolidState.Text = $"Committed solid: {(Solid.Value is { } color ? Label(color) : "none")}";
        GradientPreview.Background = Gradient.Value;
        GradientState.Text = Gradient.Value is { } brush
            ? $"Stops: {string.Join(" / ", brush.GradientStops.Select(stop =>
                $"{stop.Offset.ToString("0%", CultureInfo.InvariantCulture)} {Label(stop.Color)}"))}"
            : "Stops: none";
    }

    private static string Label(Color color) => AbstractColorPicker.FormatColor(color, ColorFormat.Hex);

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
