using AtomUI.Desktop.Controls;
using Avalonia.Threading;

namespace AtomUI.ManualExamples.Controls.DataGrid.RangeQuery;

internal sealed class SampleRangeSource(
    Action<DataGridFetchRequest, bool> requestStarted,
    Action<DataGridFetchRequest, DataGridRangeResult, bool> requestFinished) : IDataGridSource, IDisposable
{
    private readonly DataGridLocalSource<OrderRow> _store = DataGridLocalSource.Create(
        OrderRow.CreateOrders().ToArray(), OrderRow.Descriptor);
    private readonly CancellationTokenSource _lifetime = new();
    private TaskCompletionSource? _oldReply;

    public DataGridSourceSchema Schema => _store.Schema;

    public event EventHandler? Invalidated
    {
        add => _store.Invalidated += value;
        remove => _store.Invalidated -= value;
    }

    public void HoldNextUnfiltered()
    {
        _oldReply ??= new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    public void ReleaseOldReply()
    {
        _oldReply?.TrySetResult();
    }

    public async ValueTask<DataGridRangeResult> FetchAsync(DataGridFetchRequest request, CancellationToken cancellationToken)
    {
        var gate = request.Query == DataGridQuery.Empty ? _oldReply : null;
        var held = gate is not null && _holdClaimed != gate;
        if (held)
        {
            _holdClaimed = gate;
        }

        await Dispatcher.UIThread.InvokeAsync(() => requestStarted(request, held));
        if (held && gate is not null)
        {
            // Simulate a response that had already left the service when the query was replaced.
            var lifetime = _lifetime.Token;
            var oldResult = await _store.FetchAsync(request, lifetime);
            await gate.Task.WaitAsync(lifetime);
            _oldReply = null;
            _holdClaimed = null;
            await Dispatcher.UIThread.InvokeAsync(() => requestFinished(request, oldResult, true));
            return oldResult;
        }

        await Task.Delay(160, cancellationToken);
        var result = await _store.FetchAsync(request, cancellationToken);
        await Dispatcher.UIThread.InvokeAsync(() => requestFinished(request, result, false));
        return result;
    }

    private TaskCompletionSource? _holdClaimed;

    public void Dispose()
    {
        _lifetime.Cancel();
        _store.Dispose();
        _lifetime.Dispose();
    }
}
