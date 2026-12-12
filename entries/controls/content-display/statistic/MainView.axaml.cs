using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Statistic;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Weight.Value = 1248.5;
    }

    private void ChangeWeight(object? sender, RoutedEventArgs e)
    {
        Weight.Value = Equals(Weight.Value, 1248.5) ? 1310.75 : 1248.5;
    }

    private void ChangePacked(object? sender, RoutedEventArgs e)
    {
        Packed.EndValue = Packed.EndValue == 240 ? 360 : 240;
    }

    private void StartTimer(object? sender, RoutedEventArgs e)
    {
        TimerStatus.Text = "Countdown running";
        Deadline.Value = DateTime.Now.AddSeconds(5);
        TimerPrompt.IsVisible = false;
        Deadline.IsVisible = true;
    }

    private void DeadlineReached(object? sender, EventArgs e) => TimerStatus.Text = "Deadline reached";
}
