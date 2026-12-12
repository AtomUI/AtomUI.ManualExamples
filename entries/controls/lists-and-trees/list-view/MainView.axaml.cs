using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ListsAndTrees.ListView;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Shipments.ItemsSource = new ShipmentRow[]
        {
            new() { ItemKey = "ORD-1001", Group = "Packing", Content = "Office supplies", Detail = "Review the seal before loading." },
            new() { ItemKey = "ORD-1002", Group = "Packing", Content = "Label rolls", Detail = "Collect the labels from shelf P2." },
            new() { ItemKey = "ORD-1003", Group = "Dispatch", Content = "Safety labels", Detail = "Deliver the carton to Dock B." },
            new() { ItemKey = "ORD-1004", Group = "Dispatch", Content = "Tape dispensers", Detail = "Confirm the pallet number." },
            new() { ItemKey = "ORD-1005", Group = "Dispatch", Content = "Carton dividers", Detail = "Use the wide pallet." },
            new() { ItemKey = "ORD-1006", Group = "Dispatch", Content = "Seal kits", Detail = "Hand the manifest to the driver." }
        };
    }

    private void ReadSelection(object? sender, ListViewSelectionChangedEventArgs e)
    {
        Current.Text = Shipments.SelectedItem is ShipmentRow row
            ? $"Selected order: {row.ItemKey}"
            : "Selected order: none";
    }
}
