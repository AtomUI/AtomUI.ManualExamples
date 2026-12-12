using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.DataGrid.RowEditing;

public sealed class OrderRow(string orderNumber, string name)
{
    public string OrderNumber { get; } = orderNumber;
    public string Name { get; set; } = name;

    public static readonly DataGridFieldId NumberField = new(nameof(OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Name));

    public static OrderRow[] CreateInitialRows() =>
    [
        new("ORD-1001", "Office supplies"),
        new("ORD-1002", "Packing supplies"),
        new("ORD-1003", "Equipment labels")
    ];
}
