using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.ManualExamples.Controls.Navigation.PaginationPageSize;

public sealed partial class MainView : UserControl
{
    private readonly string[] _orders = Enumerable.Range(1001, 47).Select(number => $"ORD-{number}").ToArray();
    private bool _updating;
    private (int Page, int Size) _lastRequest;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        Full.Total = Simple.Total = _orders.Length;
        Full.PageSizeOptions = [10, 20, 50];
        Full.CurrentPageChanged += OnPageChanged;
        Simple.CurrentPageChanged += OnPageChanged;
        ShowResults(1, 10);
    }

    private void OnPageChanged(object? sender, PageChangedEventArgs e) => ShowResults(e.PageIndex, e.PageSize);

    private void ShowResults(int page, int pageSize)
    {
        if (_updating || _lastRequest == (page, pageSize))
        {
            return;
        }

        _updating = true;
        try
        {
            Full.PageSize = Simple.PageSize = pageSize;
            Full.CurrentPage = Simple.CurrentPage = page;

            var skip = (page - 1) * pageSize;
            var pageOrders = _orders.Skip(skip).Take(pageSize).ToArray();
            _lastRequest = (page, pageSize);
            Query.Text = $"Query: page {page} / size {pageSize}";
            RangeLabel.Text = $"Rows {skip + 1}-{skip + pageOrders.Length} of {_orders.Length} / {pageOrders.Length} returned";
            SampleRows.Text = $"First rows: {string.Join(", ", pageOrders.Take(3))}";
        }
        finally
        {
            _updating = false;
        }
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
