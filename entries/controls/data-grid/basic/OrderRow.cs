using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.DataGrid.Basics;

public sealed record OrderRow(string OrderNumber, string Name, DateOnly OrderDate)
{
    public static readonly DataGridFieldId NumberField = new(nameof(OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Name));
    public static readonly DataGridFieldId DateField = new(nameof(OrderDate));

    public static readonly DataGridLocalSourceDescriptor<OrderRow> Descriptor =
        DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name)
            .Field(DateField, row => row.OrderDate);

    public static OrderRow[] CreateInitialRows() =>
    [
        new("ORD-1001", "Office supplies", new DateOnly(2026, 12, 1)),
        new("ORD-1002", "Packing supplies", new DateOnly(2026, 12, 3)),
        new("ORD-1003", "Equipment labels", new DateOnly(2026, 12, 8))
    ];
}
