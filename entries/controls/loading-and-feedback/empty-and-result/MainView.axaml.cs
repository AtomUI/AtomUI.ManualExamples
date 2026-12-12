using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.LoadingAndFeedback.EmptyAndResult;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void FindArchived(object? sender, RoutedEventArgs e)
    {
        ShowOnly(NoOrders);
    }

    private void ClearFilter(object? sender, RoutedEventArgs e)
    {
        ShowOnly(Orders);
    }

    private void ExportManifest(object? sender, RoutedEventArgs e)
    {
        ExportResult.Status = ResultStatus.Error;
        ExportResult.Header = "Manifest export failed";
        ExportResult.SubHeader = "The dispatch file is still available to retry.";
        Retry.IsVisible = true;
        ShowOnly(ExportResult);
    }

    private void RetryExport(object? sender, RoutedEventArgs e)
    {
        ExportResult.Status = ResultStatus.Success;
        ExportResult.Header = "Manifest exported";
        ExportResult.SubHeader = "ORD-1001 is ready to hand off.";
        Retry.IsVisible = false;
    }

    private void ShowOnly(Control view)
    {
        Orders.IsVisible = ReferenceEquals(Orders, view);
        NoOrders.IsVisible = ReferenceEquals(NoOrders, view);
        ExportResult.IsVisible = ReferenceEquals(ExportResult, view);
    }
}
