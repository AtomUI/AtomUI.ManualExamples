using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.DataGrid.Selection;

public sealed record OrderRow(string OrderNumber, string Name, string Dock)
{
    public static readonly DataGridFieldId NumberField = new(nameof(OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Name));
    public static readonly DataGridFieldId DockField = new(nameof(Dock));

    public static readonly DataGridLocalSourceDescriptor<OrderRow> Descriptor =
        DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name)
            .Field(DockField, row => row.Dock);

    public static OrderRow[] CreateInitialRows() =>
    [
        new("ORD-1001", "Office supplies", "North dock"),
        new("ORD-1002", "Packing supplies", "East dock"),
        new("ORD-1003", "Equipment labels", "Returns")
    ];
}
