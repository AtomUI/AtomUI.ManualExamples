using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Input.AutoComplete;

public sealed partial class MainView : UserControl
{
    private readonly RaceLoader _loader;

    public MainView()
    {
        _loader = new RaceLoader(UpdateRequestLog);
        InitializeComponent();
        EnableBrowserPopupLayer();

        Queued.OptionsAsyncLoader = _loader;
        Queued.OptionsLoaded += (_, e) =>
        {
            if (e.Result.IsSuccess)
            {
                Applied.Text = $"Applied: {e.Predicate ?? "-"}";
            }
        };
        Queued.PropertyChanged += (_, change) =>
        {
            if (change.Property == AbstractAutoComplete.SelectedOptionProperty)
            {
                Committed.Text = $"Committed: {Queued.SelectedOption?.Header ?? "none"}";
            }
        };

        SearchInput.OptionsSource = [new AutoCompleteOption { Header = "Pack orders" }];
        NoteInput.OptionsSource =
        [
            new AutoCompleteOption { Header = "Packing handoff", Content = "Packing handoff\nCheck the shipping label." },
            new AutoCompleteOption { Header = "Packing checklist", Content = "Packing checklist\nCount cartons before sending." },
        ];

        DetachedFromVisualTree += (_, _) => _loader.Reset();
    }

    private void UpdateRequestLog()
    {
        Requested.Text = $"Requested: {_loader.Requests}";
        Returned.Text = $"Returned: {_loader.Returns}";
    }

    private void ResetRace(object? sender, RoutedEventArgs e)
    {
        _loader.Reset();
        Queued.Value = string.Empty;
        Queued.SelectedOption = null;
        Queued.OptionsSource = null;
        Applied.Text = "Applied: none";
        UpdateRequestLog();
    }

    private void RunSearch(object? sender, SearchRequestedEventArgs e) => SearchSummary.Text = $"Search: {e.Query}";

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }

    private sealed class RaceLoader(Action updateLog) : ICompleteOptionsAsyncLoader
    {
        private TaskCompletionSource<CompleteOptionsLoadResult>? _older;
        private int _run;

        public string Requests { get; private set; } = "none";
        public string Returns { get; private set; } = "none";

        public async Task<CompleteOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
        {
            CompleteOptionsLoadResult result;
            switch (context?.ToLowerInvariant())
            {
                case "p":
                    Reset();
                    _older = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    Requests = "p";
                    updateLog();
                    result = await _older.Task;
                    break;
                case "pa":
                    Requests = _older is null ? "pa" : "p, pa";
                    updateLog();
                    result = await DeliverLatestAsync(_older, _run);
                    break;
                default:
                    return new CompleteOptionsLoadResult { Data = [] };
            }

            // The demo transport logs the real response order. Honor cancellation before exposing its data.
            token.ThrowIfCancellationRequested();
            return result;
        }

        public void Reset()
        {
            _run++;
            _older?.TrySetCanceled();
            _older = null;
            Requests = "none";
            Returns = "none";
        }

        private async Task<CompleteOptionsLoadResult> DeliverLatestAsync(
            TaskCompletionSource<CompleteOptionsLoadResult>? older, int run)
        {
            await Task.Delay(220);
            if (run != _run)
            {
                return new CompleteOptionsLoadResult { Data = [] };
            }

            Returns = "pa";
            updateLog();
            if (older is not null)
            {
                _ = DeliverOlderAsync(older, run);
            }
            return CreateOptions("Pack orders", "Packing slips");
        }

        private async Task DeliverOlderAsync(TaskCompletionSource<CompleteOptionsLoadResult> older, int run)
        {
            await Task.Delay(420);
            if (run == _run && older.TrySetResult(CreateOptions("Pack archive")))
            {
                Returns = "pa, p";
                updateLog();
            }
        }

        private static CompleteOptionsLoadResult CreateOptions(params string[] values) => new()
        {
            Data = values.Select(value => (IAutoCompleteOption)new AutoCompleteOption { Header = value }).ToArray()
        };
    }
}
