using System.Collections.ObjectModel;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.ManualExamples.Controls.DataGrid.Basics;

public sealed partial class MainView : UserControl
{
    private readonly ObservableCollection<OrderRow> _rows = new(OrderRow.CreateInitialRows());
    private DataGridLocalSource<OrderRow>? _source;

    public MainView() => InitializeComponent();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _source = DataGridLocalSource.Create(_rows, OrderRow.Descriptor);
        Orders.ItemsSource = _source;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Orders.ItemsSource = null;
        _source?.Dispose();
        _source = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void AddOrder(object? sender, RoutedEventArgs e)
    {
        _rows.Add(new OrderRow("ORD-1004", "Packing tape", new DateOnly(2026, 12, 9)));
        Status.Text = "4 orders · first key ORD-1001";
        AppendButton.IsEnabled = false;
    }
}
