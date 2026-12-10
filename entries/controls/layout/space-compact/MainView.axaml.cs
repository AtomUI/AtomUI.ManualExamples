using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AtomUI.ManualExamples.Controls.Layout.SpaceCompact;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void IncreaseSpacing(object? sender, RoutedEventArgs e)
    {
        Operations.ItemSpacing = Operations.ItemSpacing == 8 ? 24 : 8;
        SpacingLabel.Text = $"Space: {Operations.ItemSpacing:F0} DIP";
    }

    private void ToggleOrientation(object? sender, RoutedEventArgs e) =>
        Operations.Orientation = Operations.Orientation == Orientation.Horizontal
            ? Orientation.Vertical
            : Orientation.Horizontal;
}
