using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.ManualExamples.Controls.DataGrid.RowEditing;

public sealed partial class MainView : UserControl
{
    private readonly OrderRow[] _rows = OrderRow.CreateInitialRows();
    private DataGridLocalSource<OrderRow>? _source;
    private DataGridEditCommitFailedEventArgs? _failedEdit;
    private int _rejectNext;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var descriptor = DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(OrderRow.NumberField, row => row.OrderNumber)
            .Field(OrderRow.NameField, row => row.Name, setter: WriteName);
        _source = DataGridLocalSource.Create(_rows, descriptor);
        Orders.ItemsSource = _source;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Orders.ItemsSource = null;
        _source?.Dispose();
        _source = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void WriteName(OrderRow row, string name)
    {
        if (Interlocked.Exchange(ref _rejectNext, 0) == 1)
        {
            throw new InvalidOperationException("The sample store rejected the name.");
        }

        row.Name = name;
    }

    private void RejectNextSave(object? sender, RoutedEventArgs e)
    {
        Interlocked.Exchange(ref _rejectNext, 1);
        Status.Text = "The next save will be rejected.";
    }

    private void KeepDraftWhileFocusLeaves(object? sender, DataGridRowEditEndingEventArgs e)
    {
        // The cancel confirmation takes focus outside the grid.
        if (e.EditAction == DataGridEditAction.Commit && !Orders.IsKeyboardFocusWithin)
        {
            e.Cancel = true;
        }
    }

    private void ReadEditEnded(object? sender, DataGridRowEditEndedEventArgs e)
    {
        if (e.EditAction == DataGridEditAction.Cancel)
        {
            ClearFailedDraft();
            Status.Text = "Edit cancelled.";
        }
        else if (_failedEdit is null)
        {
            Status.Text = "Save submitted.";
        }
    }

    private void ReadFailure(object? sender, DataGridEditCommitFailedEventArgs e)
    {
        _failedEdit = e;
        Status.Text = "Save rejected. The stored name is unchanged.";
        if (e.Values.TryGetValue(OrderRow.NameField, out var attemptedName))
        {
            FailedDraft.Text = $"Draft for {e.RowKey}: {attemptedName.GetString()}";
            FailedDraft.IsVisible = true;
        }
        Retry.IsVisible = true;
    }

    private async void RetryDraft(object? sender, RoutedEventArgs e)
    {
        if (_failedEdit is not { } attempt)
        {
            return;
        }

        Retry.IsEnabled = false;
        try
        {
            if (await Orders.EditRowAsync(attempt.RowKey, attempt.Values))
            {
                ClearFailedDraft();
                Status.Text = "Draft saved.";
            }
            else
            {
                Status.Text = "The current view cannot save this draft yet.";
            }
        }
        catch (InvalidOperationException exception)
        {
            Status.Text = exception.Message;
        }
        finally
        {
            Retry.IsEnabled = true;
        }
    }

    private void ClearFailedDraft()
    {
        _failedEdit = null;
        Retry.IsVisible = false;
        FailedDraft.IsVisible = false;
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
