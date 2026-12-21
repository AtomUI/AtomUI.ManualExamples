using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Templates;
using AtomMenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using AtomMenuItem = AtomUI.Desktop.Controls.MenuItem;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.OverlaysAndDialogs.MenuAndTreeFlyouts;

public sealed partial class MainView : UserControl
{
    private readonly AtomMenuFlyout _menu;
    private readonly RouteFlyout _routes;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        _menu = new AtomMenuFlyout
        {
            Placement = PlacementMode.BottomEdgeAlignedLeft,
            PopupHostMode = PopupHostMode.Overlay
        };
        _menu.Items.Add(CreateAction("Review manifest"));
        _menu.Items.Add(CreateAction("Print packing slip"));

        _routes = new RouteFlyout(ReadSelection)
        {
            ItemTemplate = (IDataTemplate)Resources["RouteTemplate"]!,
            Placement = PlacementMode.BottomEdgeAlignedLeft,
            ItemsSource = new ITreeItemNode[]
            {
                new TreeItemNode
                {
                    Header = "Operations", ItemKey = "operations",
                    Children =
                    [
                        new TreeItemNode { Header = "North dock", ItemKey = "north", IsLeaf = true },
                        new TreeItemNode { Header = "East dock", ItemKey = "east", IsLeaf = true }
                    ]
                }
            }
        };
    }

    private AtomMenuItem CreateAction(string label)
    {
        var item = new AtomMenuItem { Header = label };
        item.Click += (_, _) => ActionState.Text = $"Action: {label}";
        return item;
    }

    private void ReadSelection(ITreeItemNode leaf) => RouteState.Text = $"Route: {leaf.Header} ({leaf.ItemKey})";

    private void OpenMenu(object? sender, RoutedEventArgs e) => _menu.ShowAt(MenuAnchor);
    private void OpenRoutes(object? sender, RoutedEventArgs e) => _routes.ShowAt(TreeAnchor);
    private void CloseRoutes(object? sender, RoutedEventArgs e) => _routes.CloseTree();


    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.2.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }

    private sealed class RouteFlyout(Action<ITreeItemNode> selected) : TreeViewFlyout
    {
        private TreeViewFlyoutPresenter? _tree;
        private ITreeItemNode? _route;

        protected override Control CreatePresenter()
        {
            if (_tree is not null)
            {
                _tree.SelectionChanged -= OnSelectionChanged;
            }

            var tree = (TreeViewFlyoutPresenter)base.CreatePresenter();
            tree.Width = 230;
            tree.IsSelectable = true;
            tree.IsShowLine = true;
            tree.SelectedItem = _route;
            tree.SelectionChanged += OnSelectionChanged;
            _tree = tree;
            return tree;
        }

        public void CloseTree() => _tree?.Close();

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (_tree?.SelectedItem is ITreeItemNode { IsLeaf: true } leaf)
            {
                _route = leaf;
                selected(leaf);
            }
        }
    }
}
