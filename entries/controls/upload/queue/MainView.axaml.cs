using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace AtomUI.ManualExamples.Controls.Upload.Queue;

public sealed partial class MainView : UserControl
{
    private SampleFileSource? _notes;
    private UploadFile? _heldFile;
    private UploadFile? _failedLabel;

    public MainView()
    {
        InitializeComponent();

        Attachments.AllowedFileTypes = [new FilePickerFileType("Text files") { Patterns = ["*.txt"] }];
        Attachments.AdmissionPolicy = new SmallFilePolicy();
        Attachments.UploadTransport = new SampleUploadTransport();
        Attachments.BatchCompleted += HandleInputBatch;
        Attachments.FileStatusChanged += HandleStatusChanged;
        Attachments.FileRemoved += (_, e) =>
        {
            ActionSummary.Text = $"Removed: {e.File.Name}";
            ActionSummary.IsVisible = true;
            if (ReferenceEquals(e.File, _heldFile))
            {
                WatchHeldFile(null);
            }
        };
        Unloaded += ResetQueue;
    }

    private void HandleStatusChanged(object? sender, UploadFileStatusChangedEventArgs e)
    {
        var file = e.File;
        switch (e.NewStatus)
        {
            case UploadFileStatus.Failed:
                _failedLabel = file;
                RetrySummary.Text = $"{file.Name}: {file.ErrorMessage}";
                RetrySummary.IsVisible = true;
                break;
            case UploadFileStatus.Succeeded when ReferenceEquals(file, _failedLabel):
                RetrySummary.Text = $"{file.Name}: retry succeeded on the same item.";
                break;
            case UploadFileStatus.Succeeded when ReferenceEquals(file, _heldFile):
                ActionSummary.Text = $"Finished: {file.Name}";
                ActionSummary.IsVisible = true;
                break;
            case UploadFileStatus.Cancelled:
                ActionSummary.Text = $"Cancelled: {file.Name}";
                ActionSummary.IsVisible = true;
                break;
        }
    }

    private void WatchHeldFile(UploadFile? file)
    {
        if (_heldFile is not null)
        {
            _heldFile.PropertyChanged -= UpdateFinishButton;
        }
        _heldFile = file;
        if (file is not null)
        {
            file.PropertyChanged += UpdateFinishButton;
        }
        RefreshFinishButton();
    }

    private void UpdateFinishButton(object? sender, Avalonia.AvaloniaPropertyChangedEventArgs e) =>
        RefreshFinishButton();

    private void RefreshFinishButton() =>
        FinishNotesButton.IsEnabled = _heldFile is { Status: UploadFileStatus.Uploading, Progress: 50 };

    private async void AddSamples(object? sender, RoutedEventArgs e)
    {
        AddSamplesButton.IsEnabled = false;
        ResetButton.IsEnabled = false;

        _notes = new SampleFileSource("Check packing notes before dispatch.", SampleBehavior.Hold);
        try
        {
            await Attachments.AddFilesAsync(
            [
                new SampleFileSource("Order manifest for this example.").ToFile("manifest.txt"),
                new SampleFileSource("Print and check the order label.", SampleBehavior.FailOnce).ToFile("labels.txt"),
                _notes.ToFile("notes.txt"),
                new SampleFileSource("A sample with a disallowed extension.").ToFile("cover.png"),
                new SampleFileSource("A sample above the admission limit.", length: 257).ToFile("oversize.txt"),
                new SampleFileSource("A sample beyond the remaining capacity.").ToFile("spare.txt"),
            ]);
        }
        catch (Exception error)
        {
            BatchSummary.Text = $"Sample batch failed: {error.Message}";
        }
        finally
        {
            ResetButton.IsEnabled = true;
        }
    }

    private void HandleInputBatch(object? sender, UploadBatchCompletedEventArgs e)
    {
        if (e.Source == UploadSource.Programmatic)
        {
            WatchHeldFile(e.AcceptedFiles.FirstOrDefault(file => file.Name == "notes.txt"));
        }
        BatchSummary.Text = $"Input: {e.Source} / {e.Status} · Added: {e.AcceptedFiles.Count} · Rejected: {e.RejectedItems.Count}";
        RejectedSummary.Text = string.Join(" · ", e.RejectedItems.Select(item => $"{item.Name}: {Describe(item)}"));
        RejectedSummary.IsVisible = e.RejectedItems.Count > 0;
    }

    private static string Describe(UploadRejectedItem item) => item.Reason switch
    {
        UploadRejectionReason.FileTypeNotAllowed => "file type",
        UploadRejectionReason.CountLimitExceeded => "queue full",
        _ => item.Message ?? item.Reason.ToString(),
    };

    private void FinishNotes(object? sender, RoutedEventArgs e)
    {
        FinishNotesButton.IsEnabled = false;
        _notes?.Release();
    }

    private async void CancelNotes(object? sender, RoutedEventArgs e)
    {
        if (_heldFile is { } file)
        {
            await Attachments.CancelAsync(file);
        }
    }

    private async void ResetQueue(object? sender, RoutedEventArgs e)
    {
        ResetButton.IsEnabled = false;
        AddSamplesButton.IsEnabled = false;
        FinishNotesButton.IsEnabled = false;
        try
        {
            WatchHeldFile(null);
            await Attachments.ClearAsync();
            _notes = null;
            _failedLabel = null;
            BatchSummary.Text = "Input: none";
            RejectedSummary.IsVisible = RetrySummary.IsVisible = ActionSummary.IsVisible = false;
            AddSamplesButton.IsEnabled = true;
        }
        catch (Exception error)
        {
            BatchSummary.Text = $"Reset failed: {error.Message}";
        }
        finally
        {
            ResetButton.IsEnabled = true;
        }
    }
}
