using Avalonia;
using AtomUI.Controls;
using Avalonia.Layout;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.LoadingAndFeedback.Progress;

public sealed partial class MainView : UserControl
{
    public static readonly StyledProperty<double> TaskProgressProperty =
        AvaloniaProperty.Register<MainView, double>(nameof(TaskProgress), 60);

    public static readonly StyledProperty<ProgressStatus> TaskStatusProperty =
        AvaloniaProperty.Register<MainView, ProgressStatus>(nameof(TaskStatus), ProgressStatus.Normal);

    public double TaskProgress
    {
        get => GetValue(TaskProgressProperty);
        set => SetValue(TaskProgressProperty, value);
    }

    public ProgressStatus TaskStatus
    {
        get => GetValue(TaskStatusProperty);
        set => SetValue(TaskStatusProperty, value);
    }

    public MainView() => InitializeComponent();

    private void Advance(object? sender, RoutedEventArgs e)
    {
        TaskProgress = 80;
        UpdateStatus();
    }

    private void ToggleDirection(object? sender, RoutedEventArgs e)
    {
        var vertical = LineProgress.Orientation == Orientation.Horizontal;
        LineProgress.Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal;
        LineProgress.Height = vertical ? 65 : double.NaN;
        LineProgress.Width = vertical ? 90 : double.NaN;
        LineProgress.HorizontalAlignment = vertical ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;
        RotateButton.Content = vertical ? "Horizontal line" : "Vertical line";
    }

    private void ToggleError(object? sender, RoutedEventArgs e)
    {
        var interrupted = TaskStatus != ProgressStatus.Exception;
        TaskStatus = interrupted ? ProgressStatus.Exception : ProgressStatus.Normal;
        ErrorButton.Content = interrupted ? "Clear interruption" : "Mark interruption";
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        var detail = TaskStatus == ProgressStatus.Exception
            ? "dispatch interrupted"
            : "dispatch in progress";
        StatusText.Text = $"{TaskProgress:0}% · {detail}";
    }
}
