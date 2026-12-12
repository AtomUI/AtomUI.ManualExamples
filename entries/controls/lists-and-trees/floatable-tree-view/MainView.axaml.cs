using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ListsAndTrees.FloatableTreeView;

public sealed partial class MainView : UserControl
{
    private readonly RouteFlyout _flyout;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        _flyout = new RouteFlyout(ReadSelection)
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
                        new TreeItemNode { Header = "North dock", ItemKey = "north-dock", IsLeaf = true },
                        new TreeItemNode { Header = "East dock", ItemKey = "east-dock", IsLeaf = true }
                    ]
                },
                new TreeItemNode { Header = "Returns", ItemKey = "returns", IsLeaf = true }
            }
        };
        _flyout.Opened += (_, _) => PopupState.Text = "Flyout: open";
        _flyout.Closed += (_, _) => PopupState.Text = "Flyout: closed";
    }

    private void OpenRoutes(object? sender, RoutedEventArgs e) => _flyout.ShowAt(Anchor);

    private void CloseRoutes(object? sender, RoutedEventArgs e) => _flyout.CloseTree();

    private void ReadSelection(ITreeItemNode leaf) => Current.Text = $"Current route: {leaf.Header}";

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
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
            tree.IsDefaultExpandAll = true;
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
