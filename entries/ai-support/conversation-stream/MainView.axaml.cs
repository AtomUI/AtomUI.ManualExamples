using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.ManualExamples.AISupport.ConversationStream;

public sealed partial class MainView : UserControl
{
    private sealed class Conversation(string subject, string draft, Exchange first)
    {
        public string Subject { get; } = subject;
        public string Draft { get; set; } = draft;
        public List<Exchange> History { get; } = [first];
        public StackPanel Thread { get; } = new() { Spacing = 12 };
        public string Status { get; set; } = "Ready";
        public (Request Request, TextBlock Reply)? Failed { get; set; }
    }

    private Conversation _dispatch = null!;
    private Conversation _inventory = null!;
    private Conversation _current = null!;
    private CancellationTokenSource? _active;
    private TextBlock? _reply;
    private bool _follow = true;

    public MainView()
    {
        InitializeComponent();
        Reset(this, new RoutedEventArgs());
        Unloaded += (_, _) => CancelActive();
    }

    private void Reset(object? sender, RoutedEventArgs args)
    {
        CancelActive();
        _dispatch = new("Dispatch", "How do I release ORD-1001?",
            new("Which order is ready?", "ORD-1001 · Three cartons are waiting for review."));
        _inventory = new("Inventory", "How do I check stock?",
            new("What should I count?", "Start with the packing area and dispatch shelves."));
        foreach (var session in new[] { _dispatch, _inventory })
        {
            AddMessage(session, "You", session.History[0].Question);
            AddMessage(session, "Assistant", session.History[0].Answer);
        }
        Open(_dispatch);
    }

    private void SwitchSession(object? sender, RoutedEventArgs args)
    {
        _current.Draft = Prompt.Text ?? "";
        CancelActive();
        Open(sender == Dispatch ? _dispatch : _inventory);
    }

    private void Open(Conversation session)
    {
        _current = session;
        Messages.Children.Clear();
        Messages.Children.Add(session.Thread);
        Dispatch.IsEnabled = session != _dispatch;
        Inventory.IsEnabled = session != _inventory;
        Prompt.Text = session.Draft;
        FollowTail();
        UpdateActions();
    }

    private static TextBlock AddMessage(Conversation session, string author, string text)
    {
        var block = new StackPanel { Spacing = 3 };
        block.Children.Add(new TextBlock { Text = author, FontWeight = FontWeight.SemiBold });
        var body = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap };
        block.Children.Add(body);
        session.Thread.Children.Add(block);
        return body;
    }

    private void SubmitPrompt(object? sender, RoutedEventArgs args)
    {
        args.Handled = true;
        Submit(false);
    }

    private void FailOnce(object? sender, RoutedEventArgs args) => Submit(true);

    private void Submit(bool failOnce)
    {
        if (_active is not null)
        {
            return;
        }
        var question = Prompt.Text?.Trim();
        if (string.IsNullOrEmpty(question))
        {
            if (!failOnce)
            {
                Prompt.Focus();
                return;
            }
            question = "Show a checklist and interrupt the reply.";
        }
        Prompt.Text = "";
        var request = new Request(_current.Subject, question, _current.History.ToArray(), failOnce);
        AddMessage(_current, "You", question);
        var reply = AddMessage(_current, "Assistant", "");
        _ = StreamAsync(request, reply, false);
    }

    private void RetryTurn(object? sender, RoutedEventArgs args)
    {
        if (_active is null && _current.Failed is { } failed)
        {
            _ = StreamAsync(failed.Request, failed.Reply, true);
        }
    }

    private async Task StreamAsync(Request request, TextBlock reply, bool retry)
    {
        var session = _current;
        using var owner = new CancellationTokenSource();
        _active = owner;
        _reply = reply;
        session.Failed = null;
        session.Status = retry ? "Retrying" : "Streaming";
        reply.Text = "";
        FollowTail();
        UpdateActions();
        try
        {
            await foreach (var part in ReplySource.ReadAsync(request, retry, owner.Token))
            {
                owner.Token.ThrowIfCancellationRequested();
                reply.Text += part;
            }
            session.History.Add(new Exchange(request.Question, reply.Text ?? ""));
            session.Status = "Complete";
        }
        catch (OperationCanceledException) when (owner.IsCancellationRequested)
        {
            // The initiating action has already marked this reply as stopped.
        }
        catch (SampleInterruption)
        {
            session.Status = "Interrupted";
            session.Failed = (request, reply);
        }
        finally
        {
            if (ReferenceEquals(_active, owner))
            {
                _active = null;
                _reply = null;
                UpdateActions();
            }
        }
    }

    private void StopTurn(object? sender, RoutedEventArgs args) => CancelActive();

    private void CancelActive()
    {
        if (_active is not { } owner)
        {
            return;
        }
        _active = null;
        _current.Status = "Stopped";
        if (_reply is { } reply)
        {
            reply.Text += " [Stopped]";
            _reply = null;
        }
        owner.Cancel();
        UpdateActions();
    }

    private void UpdateActions()
    {
        State.Text = $"{_current.Subject} · {_current.Status} · Completed turns: {_current.History.Count}";
        Send.IsEnabled = Fail.IsEnabled = _active is null;
        Stop.IsEnabled = _active is not null;
        Retry.IsEnabled = _current.Failed is not null && _active is null;
    }

    private void OnScroll(object? sender, ScrollChangedEventArgs args)
    {
        if (args.ExtentDelta.Y != 0 || args.ViewportDelta.Y != 0)
        {
            if (_follow)
            {
                Timeline.ScrollToEnd();
            }
        }
        else if (args.OffsetDelta.Y != 0)
        {
            _follow = Timeline.Extent.Height - Timeline.Viewport.Height - Timeline.Offset.Y <= 2;
            Latest.IsEnabled = !_follow;
        }
    }

    private void ShowLatest(object? sender, RoutedEventArgs args) => FollowTail();

    private void FollowTail()
    {
        _follow = true;
        Latest.IsEnabled = false;
        Timeline.ScrollToEnd();
    }
}
