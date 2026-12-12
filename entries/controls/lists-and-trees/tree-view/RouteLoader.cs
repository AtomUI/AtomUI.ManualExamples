using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.ListsAndTrees.TreeView;

internal sealed class RouteLoader(Action<ITreeItemNode, int> onLoad) : ITreeItemNodeLoader
{
    private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _calls;

    public async Task<TreeItemLoadResult> LoadAsync(ITreeItemNode target, CancellationToken token)
    {
        onLoad(target, ++_calls);
        await _released.Task.WaitAsync(token);
        return new TreeItemLoadResult
        {
            Data =
            [
                new TreeItemNode { Header = "North dock", ItemKey = "north-dock", IsLeaf = true },
                new TreeItemNode { Header = "East dock", ItemKey = "east-dock", IsLeaf = true }
            ]
        };
    }

    public void ReleaseChildren() => _released.TrySetResult();
}
