using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.TreeSelect;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        var returns = new TreeItemNode { Header = "Returns", ItemKey = "returns" };
        Queues.ItemsSource =
        [
            new TreeItemNode
            {
                Header = "Operations", ItemKey = "operations",
                Children =
                [
                    new TreeItemNode { Header = "North dock", ItemKey = "north-dock" },
                    new TreeItemNode { Header = "East dock", ItemKey = "east-dock" },
                ],
            },
            new TreeItemNode { Header = "Support", ItemKey = "support", Children = [returns] },
        ];
        Queues.SelectedItem = returns;
        Queues.PropertyChanged += (_, _) => ShowState();
        ShowState();
    }

    private void ShowState()
    {
        Search.Text = $"Filter: {Queues.FilterValue ?? "none"}";
        var node = Queues.SelectedItem;
        Selection.Text = node is null
            ? "Selected: none"
            : $"Selected: {node.ParentNode?.Header} / {node.Header} ({node.ItemKey})";
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
