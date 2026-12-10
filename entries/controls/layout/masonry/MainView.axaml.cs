using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Layout.Masonry;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Packages.LayoutUpdated += UpdateColumns;
    }

    private void SetNarrow(object? sender, RoutedEventArgs e) => Packages.MaxWidth = 330;
    private void SetWide(object? sender, RoutedEventArgs e) => Packages.MaxWidth = 560;
    private void UpdateWidth(object? sender, SizeChangedEventArgs e) => UpdateColumns(sender, e);

    private void UpdateColumns(object? sender, EventArgs e)
    {
        var count = Packages.Items.OfType<Control>().Select(item => item.Bounds.X).Distinct().Count();
        var label = $"Available width: {Packages.Bounds.Width:F0} DIP   |   {count} column(s)";
        if (Status.Text != label)
        {
            Status.Text = label;
        }
    }
}
