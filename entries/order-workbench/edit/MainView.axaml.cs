using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using OrderWorkbench.Models;
using OrderWorkbench.Services;

namespace AtomUI.ManualExamples.OrderWorkbench.Edit;

public sealed partial class MainView : UserControl
{
    public static readonly DataGridFieldId NumberField = new(nameof(Order.OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Order.Name));
    public static readonly DataGridFieldId DateField = new(nameof(Order.OrderDate));

    private static readonly DataGridLocalSourceDescriptor<Order> RowDescriptor =
        DataGridLocalSourceDescriptor.For<Order>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name)
            .Field(DateField, row => row.OrderDate);

    private OrderQueries _queries = new();
    private OrderQuery _submitted = new(string.Empty, null, null, 1);
    private CancellationTokenSource? _activeRequest;
    private DataGridLocalSource<Order>? _visibleSource;
    private bool _updatingPager;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        OrderDates.PickerDisplayDate = new DateTime(2026, 12, 1);
    }

    protected override async void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        await ReloadAsync();
    }

    private async void OnSearchRequested(object? sender, SearchRequestedEventArgs e)
    {
        DateOnly? start = OrderDates.SelectedRange?.Start is DateTime startDate
            ? DateOnly.FromDateTime(startDate)
            : null;
        DateOnly? end = OrderDates.SelectedRange?.End is DateTime endDate
            ? DateOnly.FromDateTime(endDate)
            : null;
        await LoadAsync(new OrderQuery(e.Query.Trim(), start, end, 1));
    }

    private async void OnPageChanged(object? sender, PageChangedEventArgs e)
    {
        if (_updatingPager || _activeRequest is not null || e.PageIndex == _submitted.Page)
        {
            return;
        }

        await LoadAsync(_submitted with { Page = e.PageIndex });
    }

    private async void OnReloadClicked(object? sender, RoutedEventArgs e)
    {
        await ReloadAsync();
    }

    private async void OnSimulateFailureClicked(object? sender, RoutedEventArgs e)
    {
        await ReloadAsync(simulateFailure: true);
    }

    private Task ReloadAsync(bool simulateFailure = false)
    {
        OrderSearch.Text = _submitted.Keyword;
        OrderDates.Clear();
        OrderDates.SelectedRange = _submitted.Start is null && _submitted.End is null
            ? null
            : new DateTimeRange(_submitted.Start?.ToDateTime(TimeOnly.MinValue),
                                _submitted.End?.ToDateTime(TimeOnly.MinValue));
        return LoadAsync(_submitted, simulateFailure);
    }

    private async Task LoadAsync(OrderQuery query, bool simulateFailure = false)
    {
        _activeRequest?.Cancel();
        using var request = new CancellationTokenSource();
        _activeRequest = request;
        _submitted = query;

        QueryStatus.Text = "Loading orders...";
        RetryButton.IsVisible = false;
        OrderPages.IsVisible = false;
        ShowRows(null);

        try
        {
            var result = await _queries.FindAsync(query, simulateFailure, request.Token);
            if (!ReferenceEquals(_activeRequest, request) || request.IsCancellationRequested)
            {
                return;
            }

            _submitted = query with { Page = result.Page };
            ShowRows(result.Rows);
            UpdatePager(result);
            QueryStatus.Text = result.Total == 0
                ? "No matching orders."
                : $"{result.Total} {(result.Total == 1 ? "order" : "orders")} / Page {result.Page}";
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
            // 新查询已接管窗口，或窗口已经关闭。
        }
        catch (OrderQueryFailedException)
        {
            if (ReferenceEquals(_activeRequest, request) && !request.IsCancellationRequested)
            {
                QueryStatus.Text = "Query failed. Try again.";
                RetryButton.IsVisible = true;
            }
        }
        finally
        {
            if (ReferenceEquals(_activeRequest, request))
            {
                _activeRequest = null;
            }
        }
    }

    private void UpdatePager(OrderPage page)
    {
        _updatingPager = true;
        try
        {
            OrderPages.Total = page.Total;
            OrderPages.CurrentPage = page.Page;
            OrderPages.IsVisible = page.Total > 0;
        }
        finally
        {
            _updatingPager = false;
        }
    }

    private void ShowRows(Order[]? rows)
    {
        var previous = _visibleSource;
        _visibleSource = rows is null ? null : DataGridLocalSource.Create(rows, RowDescriptor);
        OrdersGrid.ItemsSource = _visibleSource;
        previous?.Dispose();
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        _editingOrder = null;
        _editTrigger = null;
        OrderDrawer.IsOpen = false;
        var request = _activeRequest;
        _activeRequest = null;
        request?.Cancel();
        ShowRows(null);
        base.OnUnloaded(e);
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.2.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
