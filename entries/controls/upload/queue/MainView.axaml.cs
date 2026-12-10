using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace AtomUI.ManualExamples.Controls.Upload.Queue;

public sealed partial class MainView : UserControl
{
    private SampleFileSource? _notes;
    private Guid? _failedLabelId;

    public MainView()
    {
        InitializeComponent();

        Attachments.AllowedFileTypes = [new FilePickerFileType("Text files") { Patterns = ["*.txt"] }];
        Attachments.AdmissionPolicy = new SmallFilePolicy();
        Attachments.UploadTransport = new SampleUploadTransport();
        Attachments.InputBatchCompleted += HandleInputBatch;
        Attachments.UploadTaskProgress += (_, e) =>
        {
            if (ReferenceEquals(e.UploadFileInfo.Source, _notes))
            {
                FinishNotesButton.IsEnabled = e.Progress == 50;
            }
        };
        Attachments.UploadTaskFailed += (_, e) =>
        {
            if (e.UploadFileInfo.Source is SampleFileSource { Behavior: SampleBehavior.FailOnce })
            {
                _failedLabelId = e.TaskId;
                RetrySummary.Text = $"{e.UploadFileInfo.Name}: {e.Result.UserFriendlyMessage}";
                RetrySummary.IsVisible = true;
            }
        };
        Attachments.UploadTaskCompleted += (_, e) =>
        {
            if (e.TaskId == _failedLabelId)
            {
                RetrySummary.Text = $"{e.UploadFileInfo.Name}: retry succeeded on the same item.";
            }
        };
        Attachments.UploadTaskCancelled += (_, e) =>
        {
            if (ReferenceEquals(e.UploadFileInfo.Source, _notes))
            {
                FinishNotesButton.IsEnabled = false;
            }
            CancelledSummary.Text = $"Cancelled: {e.UploadFileInfo.Name}";
            CancelledSummary.IsVisible = true;
        };
    }

    private async void AddSamples(object? sender, RoutedEventArgs e)
    {
        AddSamplesButton.IsEnabled = false;
        ResetButton.IsEnabled = false;

        _notes = new SampleFileSource("Check packing notes before dispatch.", SampleBehavior.Hold);
        try
        {
            await Attachments.EnqueueFilesAsync(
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

    private void HandleInputBatch(object? sender, UploadInputBatchCompletedEventArgs e)
    {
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

    private async void ResetQueue(object? sender, RoutedEventArgs e)
    {
        ResetButton.IsEnabled = false;
        AddSamplesButton.IsEnabled = false;
        FinishNotesButton.IsEnabled = false;
        try
        {
            await Attachments.ResetAsync();
            _notes = null;
            _failedLabelId = null;
            BatchSummary.Text = "Input: none";
            RejectedSummary.IsVisible = RetrySummary.IsVisible = CancelledSummary.IsVisible = false;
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
