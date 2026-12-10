using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.Transfer;

public sealed partial class MainView : UserControl
{
    private readonly ListItemData[] _stations =
    [
        new() { ItemKey = "pack-a", Content = "Pack A" },
        new() { ItemKey = "pack-b", Content = "Pack B" },
        new() { ItemKey = "qa", Content = "Quality check" },
    ];
    private readonly ObservableCollection<EntityKey> _listTargetKeys = ["qa"];
    private readonly ObservableCollection<EntityKey> _treeTargetKeys = ["qa"];

    public MainView()
    {
        InitializeComponent();
        List.ItemsSource = _stations;
        List.FilterValueSelector = item => (item as IListItemData)?.Content?.ToString();
        Tree.ItemsSource =
        [
            new TreeItemNode
            {
                ItemKey = "packing", Header = "Packing",
                Children =
                [
                    new TreeItemNode { ItemKey = "pack-a", Header = "Pack A" },
                    new TreeItemNode { ItemKey = "pack-b", Header = "Pack B" },
                ],
            },
            new TreeItemNode { ItemKey = "qa", Header = "Quality check" },
        ];
        List.TargetKeys = _listTargetKeys;
        Tree.TargetKeys = _treeTargetKeys;
        _listTargetKeys.CollectionChanged += (_, _) => ShowState();
        _treeTargetKeys.CollectionChanged += (_, _) => ShowState();
        ShowState();
    }

    private void ShowState()
    {
        ListState.Text = $"List target keys: {DescribeKeys(List)}";
        TreeState.Text = $"Tree target keys: {DescribeKeys(Tree)}";
    }

    private static string DescribeKeys(AbstractTransfer control) =>
        control.TargetKeys is { Count: > 0 } keys ? string.Join(", ", keys) : "none";
}
