using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.DataGrid.RowDetails;

public sealed record OrderRow(string OrderNumber, string Name, string Details)
{
    public static readonly DataGridFieldId NumberField = new(nameof(OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Name));

    public static readonly DataGridLocalSourceDescriptor<OrderRow> Descriptor =
        DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name);

    public static OrderRow[] CreateInitialRows() =>
    [
        new("ORD-1001", "Office supplies", "Dock B: check the seal before loading."),
        new("ORD-1002", "Packing supplies", "Print the packing list at station P2."),
        new("ORD-1003", "Equipment labels", "Keep these labels with the asset register.")
    ];
}
