using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using StepStatus = AtomUI.Desktop.Controls.StepsStatus;

namespace AtomUI.ManualExamples.Controls.Navigation.StepsStatus;

public sealed partial class MainView : UserControl
{
    private static readonly string[] DetailsByStep = ["Review ORD-1001", "Confirm carton for ORD-1001", "Print shipping label"];

    public MainView()
    {
        InitializeComponent();
        ShowStep(1, StepStatus.Process);
    }

    private void Previous(object? sender, RoutedEventArgs e) => ShowStep(Flow.Current - 1, StepStatus.Process);

    private void Next(object? sender, RoutedEventArgs e) => ShowStep(Flow.Current + 1, StepStatus.Process);

    private void ToggleError(object? sender, RoutedEventArgs e) =>
        ShowStep(1, Flow.Status == StepStatus.Error ? StepStatus.Process : StepStatus.Error);

    private void OnStepRequested(object? sender, StepsCurrentChangeRequestedEventArgs e) =>
        ShowStep(e.Current, StepStatus.Process);

    private void ShowStep(int requested, StepStatus status)
    {
        var current = Math.Clamp(requested, 0, DetailsByStep.Length - 1);
        Flow.Current = current;
        Flow.Status = status;
        Details.Text = $"Step {current + 1} / {status} / {DetailsByStep[current]}";
    }
}
