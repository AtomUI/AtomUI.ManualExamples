using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.DataGrid.RangeQuery;

public sealed record OrderRow(string OrderNumber, string Name, DateOnly OrderDate, string Status)
{
    public static readonly DataGridFieldId NumberField = new(nameof(OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Name));
    public static readonly DataGridFieldId DateField = new(nameof(OrderDate));
    public static readonly DataGridFieldId StatusField = new(nameof(Status));
    public static readonly DataGridOperatorId EqualStatus = new("status-equals");

    public static readonly DataGridLocalSourceDescriptor<OrderRow> Descriptor =
        DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name)
            .Field(DateField, row => row.OrderDate)
            .Field(StatusField, row => row.Status, canGroup: true, filters:
            [
                new DataGridLocalFilter<string>(EqualStatus, 1, 1, DataGridScalarKinds.String,
                    (status, values) => status.Equals(values[0].GetString(), StringComparison.Ordinal))
            ]);

    public static IEnumerable<OrderRow> CreateOrders()
    {
        yield return new OrderRow("ORD-1001", "Office supplies", new DateOnly(2026, 12, 1), "Ready");
        yield return new OrderRow("ORD-1002", "Packing supplies", new DateOnly(2026, 12, 3), "Packing");
        yield return new OrderRow("ORD-1003", "Equipment labels", new DateOnly(2026, 12, 8), "Ready");

        for (var index = 4; index <= 180; index++)
        {
            yield return new OrderRow($"ORD-{1000 + index}", $"Stock order {index:000}",
                new DateOnly(2026, 12, 8).AddDays(index - 3), index % 2 == 0 ? "Packing" : "Ready");
        }
    }
}
