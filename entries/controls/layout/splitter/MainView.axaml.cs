using Avalonia.Controls;
using Avalonia.Interactivity;
using SplitterControl = AtomUI.Desktop.Controls.Splitter;

namespace AtomUI.ManualExamples.Controls.Layout.Splitter;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        ListPane.SizeChanged += ReadWidth;
        DetailPane.SizeChanged += ReadWidth;
    }

    private void ToggleList(object? sender, RoutedEventArgs e) =>
        ListPane.SetCurrentValue(SplitterControl.IsCollapsedProperty, !SplitterControl.GetIsCollapsed(ListPane));

    private void ReadWidth(object? sender, SizeChangedEventArgs e)
    {
        Widths.Text = $"List: {ListPane.Bounds.Width:F0}   Details: {DetailPane.Bounds.Width:F0} DIP";
        Toggle.Content = SplitterControl.GetIsCollapsed(ListPane) ? "Restore list" : "Collapse list";
    }
}
