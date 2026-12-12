using System.Runtime.CompilerServices;

namespace AtomUI.ManualExamples.AISupport.ConversationStream;

internal sealed record Exchange(string Question, string Answer);
internal sealed record Request(string Subject, string Question, Exchange[] History, bool FailOnce);
internal sealed class SampleInterruption : Exception;

internal static class ReplySource
{
    public static async IAsyncEnumerable<string> ReadAsync(
        Request request, bool retry, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string[] steps = request.Subject == "Dispatch"
            ? ["Match the recipient and delivery address against order ORD-1001.",
               "Count three cartons of office supplies and compare the labels.",
               "Check the tracking number before releasing the order.",
               "Log the handoff time and the name of the reviewer."]
            : ["Count the cartons in the packing area and the dispatch area separately.",
               "Compare the physical count with the stock ledger.",
               "Recount any mismatched shelf before recording an adjustment.",
               "Save the corrected quantity and the reason for the difference."];

        await Task.Delay(350, cancellationToken);
        yield return $"{request.Subject} checklist · Prior turns: {request.History.Length}";
        for (var i = 0; i < steps.Length; i++)
        {
            await Task.Delay(950, cancellationToken);
            if (i == 1 && request.FailOnce && !retry)
            {
                throw new SampleInterruption();
            }
            yield return $"\n\n{i + 1}. {steps[i]}";
        }
    }
}
