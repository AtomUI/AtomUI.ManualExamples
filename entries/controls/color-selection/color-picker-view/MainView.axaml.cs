using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.ManualExamples.Controls.ColorSelection.ColorPickerView;

public sealed partial class MainView : UserControl
{
    private static readonly Color Blue = Color.Parse("#1677FF");
    private static readonly Color Teal = Color.Parse("#13C2C2");
    private static readonly Color Purple = Color.Parse("#722ED1");
    private static readonly Color Amber = Color.Parse("#FA8C16");

    public MainView()
    {
        InitializeComponent();
        SolidEditor.PaletteGroup = [new ColorPickerPalette("Brand colors", true, [Blue, Amber, Teal, Purple])];
        GradientEditor.PaletteGroup = [new ColorPickerPalette("Brand colors", true, [Blue, Amber, Teal, Purple])];
        SolidEditor.Value = Blue;
        GradientEditor.Value = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = [new GradientStop(Blue, 0), new GradientStop(Teal, 0.5), new GradientStop(Purple, 1)],
        };
        SolidEditor.ValueChanged += (_, _) => ShowDrafts();
        GradientEditor.GradientValueChanged += (_, _) => ShowDrafts();
        ShowDrafts();
        UpdateAppliedPreview();
    }

    private void ShowDrafts()
    {
        SolidDraft.Text = $"Draft solid: {Label(SolidEditor.Value)}";
        GradientDraft.Text = $"Draft stops: {Describe(GradientEditor.Value)}";
    }

    private void ApplyColors(object? sender, RoutedEventArgs e) => UpdateAppliedPreview();

    private void UpdateAppliedPreview()
    {
        var solid = SolidEditor.Value;
        var gradient = Snapshot(GradientEditor.Value);
        AppliedSolid.Background = new SolidColorBrush(solid);
        AppliedGradient.Background = gradient;
        SolidState.Text = $"Applied solid: {Label(solid)}";
        GradientState.Text = $"Applied stops: {Describe(gradient)}";
    }

    private static LinearGradientBrush? Snapshot(LinearGradientBrush? brush) => brush is null ? null : new LinearGradientBrush
    {
        StartPoint = brush.StartPoint,
        EndPoint = brush.EndPoint,
        Opacity = brush.Opacity,
        SpreadMethod = brush.SpreadMethod,
        GradientStops = [.. brush.GradientStops.Select(stop => new GradientStop(stop.Color, stop.Offset))],
    };

    private static string Label(Color color) => AbstractColorPicker.FormatColor(color, ColorFormat.Hex);

    private static string Describe(LinearGradientBrush? brush) => brush is null ? "none"
        : string.Join(" / ", brush.GradientStops.Select(stop =>
            $"{stop.Offset.ToString("0%", CultureInfo.InvariantCulture)} {Label(stop.Color)}"));
}
