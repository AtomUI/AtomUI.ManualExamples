using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ListsAndTrees.TreeView;

public sealed partial class MainView : UserControl
{
    private readonly RouteLoader _loader;

    public MainView()
    {
        InitializeComponent();
        _loader = new RouteLoader(ShowRequest);
        Routes.DataLoader = _loader;
        Routes.ItemsSource = new ITreeItemNode[]
        {
            new BindableTreeItemNode { Header = "Operations", ItemKey = "operations", IsLeaf = false },
            new TreeItemNode { Header = "Returns", ItemKey = "returns", IsLeaf = true }
        };
    }

    private void ShowRequest(ITreeItemNode node, int calls)
    {
        Requests.Text = $"Loader calls: {calls} ({node.ItemKey})";
        Loading.Text = "Waiting for Operations children.";
        Release.IsEnabled = true;
    }

    private void ReleaseChildren(object? sender, RoutedEventArgs e) => _loader.ReleaseChildren();

    private void ReadLoadResult(object? sender, TreeViewItemLoadedEventArgs e)
    {
        Release.IsEnabled = false;
        Loading.Text = e.Result.IsSuccess
            ? $"Loaded {e.Result.Data?.Count ?? 0} children."
            : "Loading stopped. Reopen the example to replay.";
    }

    private void ReadSelection(object? sender, SelectionChangedEventArgs e)
    {
        Current.Text = Routes.SelectedItem is ITreeItemNode node
            ? $"Selected node: {node.ItemKey}"
            : "Selected node: none";
    }
}
