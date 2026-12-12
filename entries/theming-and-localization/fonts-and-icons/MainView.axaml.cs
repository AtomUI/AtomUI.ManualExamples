using AtomUI.Fonts.AlibabaSans;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.ManualExamples.ThemingAndLocalization.FontsAndIcons;

public sealed partial class MainView : UserControl
{
    private int _searchCount;

    public MainView()
    {
        InitializeComponent();
        SampleText.FontFamily = new FontFamily(AlibabaSansFontConstants.FontFamily);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var layout = SampleText.TextLayout;
        LatinFamily.Text = $"Latin glyphs: {ResolveFamilies(layout, char.IsAsciiLetter)}";
        HanFamily.Text = $"Han glyphs: {ResolveFamilies(layout, c => c is >= '\u4e00' and <= '\u9fff')}";
    }

    private static string ResolveFamilies(TextLayout layout, Func<char, bool> includesCharacter) =>
        string.Join(", ", layout.TextLines
            .SelectMany(line => line.TextRuns)
            .OfType<ShapedTextRun>()
            .Where(run => run.Text.ToString().Any(includesCharacter))
            .Select(run => run.GlyphRun.GlyphTypeface.FamilyName)
            .Distinct(StringComparer.Ordinal));

    private void ToggleFontSize(object? sender, RoutedEventArgs e)
    {
        SampleText.FontSize = SampleText.FontSize == 20 ? 24 : 20;
        UpdateMetrics();
    }

    private void ToggleLineHeight(object? sender, RoutedEventArgs e)
    {
        SampleText.LineHeight = SampleText.LineHeight == 32 ? 40 : 32;
        UpdateMetrics();
    }

    private void UpdateMetrics() =>
        Metrics.Text = $"{SampleText.FontSize:0} DIP text / {SampleText.LineHeight:0} DIP line height";

    private void SearchOrders(object? sender, RoutedEventArgs e) =>
        SearchCount.Text = $"Search requests: {++_searchCount}";
}
