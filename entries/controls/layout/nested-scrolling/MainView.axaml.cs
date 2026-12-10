using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using ExampleButton = AtomUI.Desktop.Controls.Button;

namespace AtomUI.ManualExamples.Controls.Layout.NestedScrolling;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        for (var index = 1; index <= 20; index++)
        {
            Rows.Children.Add(new ExampleButton
            {
                Content = $"Order {index:00}",
                Height = 34,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left
            });
        }

        Inner.ScrollChanged += UpdateOffsets;
        Outer.ScrollChanged += UpdateOffsets;
        UpdateOffsets(null, null);
    }

    private void ToggleChaining(object? sender, RoutedEventArgs e)
    {
        Inner.IsScrollChainingEnabled = !Inner.IsScrollChainingEnabled;
        ChainButton.Content = Inner.IsScrollChainingEnabled ? "Chaining on" : "Chaining off";
    }

    private void Reset(object? sender, RoutedEventArgs e)
    {
        Inner.Offset = default;
        Outer.Offset = default;
    }

    private void UpdateOffsets(object? sender, ScrollChangedEventArgs? e) =>
        Offsets.Text = $"Inner: {Inner.Offset.Y:F0}   Outer: {Outer.Offset.Y:F0} DIP";
}
