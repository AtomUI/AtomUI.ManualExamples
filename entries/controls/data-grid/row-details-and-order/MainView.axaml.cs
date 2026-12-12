using System.Collections.ObjectModel;
using System.Collections.Specialized;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.ManualExamples.Controls.DataGrid.RowDetails;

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
        _rows.CollectionChanged += ReadOrder;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _rows.CollectionChanged -= ReadOrder;
        Orders.ItemsSource = null;
        _source?.Dispose();
        _source = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void ReadOrder(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RowOrder.Text = $"Order: {string.Join(", ", _rows.Select(row => row.OrderNumber))}";
    }
}
