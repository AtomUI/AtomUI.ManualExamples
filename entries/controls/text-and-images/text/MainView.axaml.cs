using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.TextAndImages.Text;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ShowOrderDetails(object? sender, RoutedEventArgs e)
    {
        LinkStatus.Text = "Opened order ORD-1001.";
    }
}
