using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Navigation.NavigationPath;

public sealed partial class MainView : UserControl
{
    private readonly NavNode _outbound = new() { Header = "Outbound orders", ItemKey = "outbound" };
    private readonly NavNode _drafts = new() { Header = "Drafts", ItemKey = "drafts" };
    private readonly NavNode _packing = new() { Header = "Packing", ItemKey = "packing" };

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        _outbound.Entries.Add(_drafts);
        _outbound.Entries.Add(_packing);
        var workspace = new NavGroup { Header = "Workspace" };
        workspace.Entries.Add(_outbound);
        workspace.Entries.Add(new NavDivider());
        workspace.Entries.Add(new NavNode { Header = "Catalog", ItemKey = "catalog" });
        Side.ItemsSource = new INavEntry[] { workspace };
        Side.SetNodeExpanded(_outbound, true);
        Side.SelectedItem = _drafts;
        ShowSide(_drafts);

        var reports = new NavNode { Header = "Reports", ItemKey = "reports" };
        reports.Entries.Add(new NavNode { Header = "Daily dispatch", ItemKey = "dispatch" });
        reports.Entries.Add(new NavNode { Header = "Inventory summary", ItemKey = "summary" });
        Top.ItemsSource = new INavEntry[] { reports, new NavNode { Header = "Overview", ItemKey = "overview" } };
    }

    private void SelectPacking(object? sender, RoutedEventArgs e)
    {
        Side.SetNodeExpanded(_outbound, true);
        Side.SelectedItem = _packing;
        ShowSide(_packing);
    }

    private void ShowSide(INavNode node) => SideSelection.Text = $"Sidebar: {node.Header}";

    private void OnSideSelected(object? sender, NavNodeSelectedEventArgs e) => ShowSide(e.Node);

    private void OnTopSelected(object? sender, NavNodeSelectedEventArgs e) => TopSelection.Text = $"Top: {e.Node.Header}";

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.2.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
