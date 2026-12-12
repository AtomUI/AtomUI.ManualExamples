using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.DataGrid.Columns;

public sealed record OrderRow(string OrderNumber, string Name, decimal? Amount, bool Verified, string Status, string Dock)
{
    public static readonly DataGridFieldId NumberField = new(nameof(OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Name));
    public static readonly DataGridFieldId AmountField = new(nameof(Amount));
    public static readonly DataGridFieldId VerifiedField = new(nameof(Verified));
    public static readonly DataGridFieldId StatusField = new(nameof(Status));
    public static readonly DataGridFieldId DockField = new(nameof(Dock));

    public static readonly DataGridLocalSourceDescriptor<OrderRow> Descriptor =
        DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name)
            .Field(AmountField, row => row.Amount)
            .Field(VerifiedField, row => row.Verified)
            .Field(StatusField, row => row.Status)
            .Field(DockField, row => row.Dock);

    public static OrderRow[] CreateInitialRows() =>
    [
        new("ORD-1001", "Office supplies", 128.5m, true, "Ready", "North dock"),
        new("ORD-1002", "Packing supplies", 75m, false, "Packing", "East dock"),
        new("ORD-1003", "Equipment labels", null, false, "Review", "Returns")
    ];
}
