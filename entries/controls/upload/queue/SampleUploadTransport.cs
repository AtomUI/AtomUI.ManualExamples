using System.Text;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;

namespace AtomUI.ManualExamples.Controls.Upload.Queue;

internal sealed class SmallFilePolicy : IUploadAdmissionPolicy
{
    public const int MaxBytes = 256;

    public ValueTask<UploadAdmissionDecision> EvaluateAsync(
        UploadAdmissionContext context,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var decision = context.File.Size is >= 0 and <= MaxBytes
            ? UploadAdmissionDecision.Accept()
            : UploadAdmissionDecision.Reject("size", "size limit");
        return ValueTask.FromResult(decision);
    }
}

internal enum SampleBehavior
{
    Complete,
    FailOnce,
    Hold,
}

internal sealed class SampleFileSource(
    string content,
    SampleBehavior behavior = SampleBehavior.Complete,
    int length = 64) : IUploadFileSource
{
    private readonly byte[] _content = Encoding.UTF8.GetBytes(content.PadRight(length));
    private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _attempts;

    public SampleBehavior Behavior { get; } = behavior;

    public UploadFileInfo ToFile(string name) => new(name, this, size: _content.Length);

    public bool IsFirstAttempt() => Interlocked.Increment(ref _attempts) == 1;

    public void Release() => _release.TrySetResult();

    public Task WaitToFinishAsync(CancellationToken cancellationToken) => _release.Task.WaitAsync(cancellationToken);

    public ValueTask<Stream> OpenReadAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<Stream>(new MemoryStream(_content, writable: false));
    }
}

internal sealed class SampleUploadTransport : IUploadTransport
{
    public async Task<UploadResult> UploadAsync(
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken)
    {
        var sample = request.Source as SampleFileSource;
        var failThisAttempt = sample is { Behavior: SampleBehavior.FailOnce } && sample.IsFirstAttempt();
        await using var content = await request.Source.OpenReadAsync(cancellationToken);
        var buffer = new byte[32];
        var bytesRead = 0L;
        while (true)
        {
            var count = await content.ReadAsync(buffer.AsMemory(), cancellationToken);
            if (count == 0)
            {
                break;
            }

            bytesRead += count;
            if (bytesRead > SmallFilePolicy.MaxBytes)
            {
                return UploadResult.Failure(UploadErrorKind.File, "size limit");
            }

            await Task.Delay(120, cancellationToken);
            progress.Report(new UploadProgress(bytesRead, request.Size));
            if (failThisAttempt)
            {
                return UploadResult.Failure(UploadErrorKind.Server, "Sample interruption. Retry this file.");
            }

            if (sample is { Behavior: SampleBehavior.Hold })
            {
                await sample.WaitToFinishAsync(cancellationToken);
            }
        }

        return UploadResult.Success();
    }
}
