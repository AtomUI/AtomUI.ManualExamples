using Avalonia.Interactivity;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.Segmented;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Views.SelectionChanged += (_, _) => ShowView();
        ShowView();
    }

    private void ShowOverview(object? sender, RoutedEventArgs e) => Views.SelectedIndex = 0;

    private void ShowView()
    {
        var exceptions = Views.SelectedIndex == 1;
        Current.Text = exceptions ? "Exceptions" : "Overview";
        Detail.Text = exceptions ? "2 orders need a packing review." : "12 orders are ready to pack.";
    }
}
