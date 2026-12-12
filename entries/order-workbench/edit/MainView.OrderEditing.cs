using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Interactivity;
using OrderWorkbench.Models;
using Button = AtomUI.Desktop.Controls.Button;

namespace AtomUI.ManualExamples.OrderWorkbench.Edit;

public sealed partial class MainView
{
    private const string InitialEditStatus = "Select Edit on an order to open its draft.";
    private Order? _editingOrder;
    private Button? _editTrigger;

    private void OnEditRowClicked(object? sender, RoutedEventArgs e)
    {
        if (_editingOrder is not null || sender is not Button { DataContext: Order order } trigger)
        {
            return;
        }

        _editingOrder = order;
        _editTrigger = trigger;
        EditOrderInfo.Text = $"{order.OrderNumber} · {order.OrderDate:yyyy-MM-dd}";
        OrderForm.InitialValues = new FormValues { ["name"] = order.Name, ["note"] = string.Empty };
        DrawerBody.Offset = new Vector(0, 0);
        OrderDrawer.IsOpen = true;
    }

    private void OnOrderDrawerOpened(object? sender, EventArgs e) => ResetDraft();

    private void OnEditResetClicked(object? sender, RoutedEventArgs e) => ResetDraft();

    private void ResetDraft()
    {
        OrderForm.Reset();
        OrderName.Focus();
    }

    private void OnEditCancelClicked(object? sender, RoutedEventArgs e) => OrderDrawer.IsOpen = false;

    private void OnEditSaveClicked(object? sender, RoutedEventArgs e) => OrderForm.Submit();

    private void OnOrderSubmitFailed(object? sender, FormValidateReport e) => OrderName.Focus();

    private void OnOrderSubmitted(object? sender, FormSubmittedEventArgs e)
    {
        if (_editingOrder is not { } order || !OrderDrawer.IsOpen ||
            !e.Values.TryGetValue("name", out var value) || value is not string name)
        {
            return;
        }

        order.Name = name.Trim();
        EditResult.Text = $"Saved {order.OrderNumber} · {order.Name}";
        OrderDrawer.IsOpen = false;
    }

    private void OnOrderDrawerClosed(object? sender, EventArgs e)
    {
        var orderNumber = _editingOrder?.OrderNumber;
        var trigger = _editTrigger;
        _editingOrder = null;
        _editTrigger = null;
        if (orderNumber is null)
        {
            return;
        }

        if (trigger?.DataContext is Order row && row.OrderNumber == orderNumber && trigger.Focus())
        {
            return;
        }

        OrderSearch.Focus();
    }

    private async void ResetSample(object? sender, RoutedEventArgs e)
    {
        _queries = new();
        _submitted = new(string.Empty, null, null, 1);
        EditResult.Text = InitialEditStatus;
        IncludeNotes.IsChecked = false;
        await ReloadAsync();
    }
}
