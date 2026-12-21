using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Layout.Responsive;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Indicator.MediaBreakPointChanged += (_, _) => Scope.PublishBreakpoint(Indicator.MediaBreakPoint);
        FlexItems.LayoutUpdated += UpdateFlexLineCount;
    }

    private void SetNarrow(object? sender, RoutedEventArgs e) => Scope.MaxWidth = 400;
    private void HandleCompactClick(object? sender, RoutedEventArgs e) => Scope.MaxWidth = 504;
    private void HandleEditClick(object? sender, RoutedEventArgs e) =>
        Dispatch.Text = Dispatch.Text == "Dispatch order" ? "Editing shipment" : "Dispatch order";

    private void SetWide(object? sender, RoutedEventArgs e) => Scope.MaxWidth = 720;

    private void OnScopeSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var width = e.NewSize.Width;
        // This example deliberately uses just two ranges for the local preview.
        Indicator.MediaBreakPoint = width >= 576 ? MediaBreakPoint.Small : MediaBreakPoint.ExtraSmall;
        Scope.PublishBreakpoint(Indicator.MediaBreakPoint);
        Status.Text = $"Preview width: {width:F0} DIP   |   {Scope.MediaBreakPoint}";
    }

    private void UpdateFlexLineCount(object? sender, EventArgs e)
    {
        var lines = FlexItems.Children.Select(child => child.Bounds.Y).Distinct().Count();
        var label = $"Flex wrap: {lines} line(s)";
        if (FlexStatus.Text != label)
        {
            FlexStatus.Text = label;
        }
    }
}

public sealed class PreviewScope : ContentControl, IMediaBreakAwareControl
{
    public MediaBreakPoint MediaBreakPoint { get; private set; } = MediaBreakPoint.ExtraSmall;

    public event EventHandler<MediaBreakPointChangedEventArgs>? MediaBreakPointChanged;

    internal void PublishBreakpoint(MediaBreakPoint breakpoint)
    {
        if (MediaBreakPoint != breakpoint)
        {
            MediaBreakPoint = breakpoint;
            MediaBreakPointChanged?.Invoke(this, new MediaBreakPointChangedEventArgs(breakpoint));
        }
    }
}
