using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.ManualExamples.Controls.DataGrid.Columns;

public sealed partial class MainView : UserControl
{
    private DataGridLocalSource<OrderRow>? _source;

    public MainView() => InitializeComponent();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _source = DataGridLocalSource.Create(OrderRow.CreateInitialRows(), OrderRow.Descriptor);
        Orders.ItemsSource = _source;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Orders.ItemsSource = null;
        _source?.Dispose();
        _source = null;
        base.OnDetachedFromVisualTree(e);
    }
}
