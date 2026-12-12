using AtomUI.Controls.Data;

namespace AtomUI.ManualExamples.Controls.ListsAndTrees.ListView;

public sealed class ShipmentRow : ListItemData
{
    public required string Detail { get; init; }

    public string DetailsLabel => $"Details for {ItemKey}";

    public bool IsDetailsOpen { get; set; }
}
