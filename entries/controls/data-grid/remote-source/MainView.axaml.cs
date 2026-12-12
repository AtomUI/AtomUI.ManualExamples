using AtomUI.Desktop.Controls;
using GridControl = AtomUI.Desktop.Controls.DataGrid;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.ManualExamples.Controls.DataGrid.RangeQuery;

public sealed partial class MainView : UserControl
{
    private SampleRangeSource? _source;
    private static readonly DataGridQuery ReadyNewest = new(
        [new DataGridSort(OrderRow.DateField, DataGridSortDirection.Descending)],
        [new DataGridFilter(OrderRow.StatusField, OrderRow.EqualStatus, [DataGridScalar.FromString("Ready")])],
        []);

    private static readonly DataGridQuery Grouped = DataGridQuery.Empty.WithGroups(
        [new DataGridGroup(OrderRow.StatusField, DataGridSortDirection.Ascending)]);

    public MainView()
    {
        InitializeComponent();
        Orders.PropertyChanged += (_, e) =>
        {
            if (e.Property == GridControl.AppliedQueryProperty || e.Property == GridControl.TotalItemCountProperty)
            {
                Applied.Text = $"Applied: {Describe(Orders.AppliedQuery)} · {Orders.TotalItemCount} rows";
            }
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _source = new SampleRangeSource(SetRequest, SetReply);
        Orders.ItemsSource = _source;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Orders.ItemsSource = null;
        _source?.Dispose();
        _source = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void SetRequest(DataGridFetchRequest request, bool held)
    {
        var mode = request.PageRequest is { } page ? $"page offset {page.DataStartIndex}" : "continuous";
        Ask.Text = $"Request r{request.QueryRevision}: {request.Range.StartIndex} + {request.Range.Count} · {mode}";
        if (held)
        {
            Hold.IsEnabled = false;
            Release.IsEnabled = true;
            Reply.Text = "Old request held. Choose Ready newest.";
        }
    }

    private void SetReply(DataGridFetchRequest request, DataGridRangeResult result, bool held)
    {
        Reply.Text = held
            ? $"Old reply returned: r{request.QueryRevision} · {result.Entries.Length} entries"
            : $"Reply r{request.QueryRevision}: {result.StartIndex} + {result.Entries.Length} · {Describe(request.Query)}";
        if (held)
        {
            Hold.IsEnabled = true;
            Release.IsEnabled = false;
        }
    }

    private void ShowAll(object? sender, RoutedEventArgs e) => Orders.Query = DataGridQuery.Empty;
    private void ShowReadyNewest(object? sender, RoutedEventArgs e) => Orders.Query = ReadyNewest;
    private void GroupByStatus(object? sender, RoutedEventArgs e) => Orders.Query = Grouped;

    private void TogglePages(object? sender, RoutedEventArgs e)
    {
        Orders.PageSize = Orders.PageSize == 0 ? 10 : 0;
        PageButton.Content = Orders.PageSize == 0 ? "Turn pages on" : "Turn pages off";
    }

    private void HoldOldReply(object? sender, RoutedEventArgs e)
    {
        if (_source is null)
        {
            return;
        }

        _source.HoldNextUnfiltered();
        if (Orders.Query == DataGridQuery.Empty)
        {
            Orders.Reload();
        }
        else
        {
            Orders.Query = DataGridQuery.Empty;
        }
    }

    private void ReleaseOldReply(object? sender, RoutedEventArgs e) => _source?.ReleaseOldReply();

    private static string Describe(DataGridQuery query) =>
        query.Groups.Length > 0 ? "Grouped by status" :
        query.Filters.Length > 0 ? "Ready / newest first" : "All orders";
}
