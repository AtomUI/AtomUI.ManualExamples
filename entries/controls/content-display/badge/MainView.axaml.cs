using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Badge;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void CycleCount(object? sender, RoutedEventArgs e)
    {
        Queue.Count = Queue.Count switch
        {
            3 => 12,
            12 => 0,
            _ => 3
        };
    }

    private void ToggleDot(object? sender, RoutedEventArgs e) => Scanner.BadgeIsVisible = !Scanner.BadgeIsVisible;

    private void ResizeCard(object? sender, RoutedEventArgs e)
    {
        Ribbon.Width = Ribbon.Width == 250 ? 360 : 250;
    }
}
