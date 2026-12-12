using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.LoadingAndFeedback.LoadingAndSkeleton;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ToggleLoading(object? sender, RoutedEventArgs e)
    {
        var busy = !Refresh.IsSpinning;
        Refresh.IsSpinning = busy;
        Placeholder.IsLoading = busy;
        Toggle.Content = busy ? "Finish loading" : "Start loading";
        Status.Text = busy ? "Waiting for order details." : "Order details loaded.";
        if (!busy)
        {
            RefreshDetail.Text = "Office supplies · Dock B · refreshed";
        }
    }
}
