using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.BorderBeam;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ToggleDuration(object? sender, RoutedEventArgs e)
    {
        var moving = Beam.Duration > TimeSpan.Zero;
        Beam.Duration = moving ? TimeSpan.Zero : TimeSpan.FromSeconds(3);
        MotionButton.Content = moving ? "Resume beam" : "Hold beam still";
    }

    private void ToggleBeam(object? sender, RoutedEventArgs e)
    {
        Beam.IsMotionEnabled = !Beam.IsMotionEnabled;
        ShowButton.Content = Beam.IsMotionEnabled ? "Hide beam" : "Show beam";
    }
}
