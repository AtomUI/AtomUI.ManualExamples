using Avalonia.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.TextAndImages.TextMotion;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void Replay(object? sender, RoutedEventArgs e) => Heading.Replay();

    private void SwitchLabel(object? sender, RoutedEventArgs e)
    {
        Status.Text = Status.Text == "Ready" ? "Queued" : "Ready";
    }

    private void ToggleWork(object? sender, RoutedEventArgs e)
    {
        var active = !Work.IsActive;
        Work.Text = active ? "Syncing order" : "Sync complete";
        Work.IsActive = active;
        WorkButton.Content = active ? "Finish sync" : "Start sync";
    }

    private void ChangeMotion(object? sender, RoutedEventArgs e)
    {
        var enabled = sender is not ToggleButton { IsChecked: true };
        Heading.IsMotionEnabled = enabled;
        Status.IsMotionEnabled = enabled;
        Work.IsMotionEnabled = enabled;
    }
}
