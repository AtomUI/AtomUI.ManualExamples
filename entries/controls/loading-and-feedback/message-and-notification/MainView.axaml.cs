using AtomUI.Desktop.Controls;
using Avalonia;
using AtomButton = AtomUI.Desktop.Controls.Button;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.LoadingAndFeedback.MessageAndNotification;

public sealed partial class MainView : UserControl
{
    private WindowMessageManager? _messages;
    private WindowNotificationManager? _notices;
    private int _messageCount;
    private int _noticeCount;

    public MainView() => InitializeComponent();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (TopLevel.GetTopLevel(this) is { } host)
        {
            _messages = new WindowMessageManager(host)
            {
                Position = NotificationPosition.TopCenter,
                MaxItems = 2,
                HoverPauseMode = FeedbackHoverPauseMode.None
            };
            _notices = new WindowNotificationManager(host)
            {
                Position = NotificationPosition.BottomRight,
                MaxItems = 1,
                HoverPauseMode = FeedbackHoverPauseMode.None
            };
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _messages?.Dispose();
        _notices?.Dispose();
        _messages = null;
        _notices = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void ShowMessage(object? sender, RoutedEventArgs e)
    {
        _messages?.Show(new Message("ORD-1001 saved")
        {
            Type = MessageType.Success,
            Expiration = TimeSpan.FromSeconds(4),
            OnClose = () => ClosedMessages.Text = $"Messages closed: {++_messageCount}"
        });
    }

    private void ShowReviewNotice(object? sender, RoutedEventArgs e)
    {
        var review = new AtomButton { Content = "Mark reviewed" };
        review.Click += (_, _) =>
        {
            ReviewState.Text = "Review complete";
            _notices?.DestroyAll();
        };
        _notices?.Show(new Notification("Dispatch review", "Confirm the seal for ORD-1001.")
        {
            Expiration = TimeSpan.Zero,
            Actions = review,
            OnClose = OnNoticeClosed
        });
    }

    private void ShowTimedNotice(object? sender, RoutedEventArgs e)
    {
        _notices?.Show(new Notification("Manifest exported", "ORD-1001 is ready to hand off.")
        {
            Type = NotificationType.Success,
            Expiration = TimeSpan.FromSeconds(4),
            IsProgressBarEnabled = true,
            OnClose = OnNoticeClosed
        });
    }

    private void OnNoticeClosed() => ClosedNotices.Text = $"Notices closed: {++_noticeCount}";
}
