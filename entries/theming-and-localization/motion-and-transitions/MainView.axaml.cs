using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Animations;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.ThemingAndLocalization.MotionAndTransitions;

public sealed partial class MainView : UserControl
{
    private static readonly FadeOutMotion CardFade = new(TimeSpan.FromMilliseconds(1200), fillMode: FillMode.None);
    private CancellationTokenSource? _cardRequest;
    private bool _reduceMotion;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        NotePopup.Opened += (_, _) => NoteStatus.Text = "Note host: opened";
        NotePopup.Closed += (_, _) => NoteStatus.Text = "Note host: closed";
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ApplyMotionPreference();
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        NotePopup.IsMotionEnabled = false;
        NotePopup.IsOpen = false;
        _cardRequest?.Cancel();
        base.OnUnloaded(e);
    }

    private void OpenNote(object? sender, RoutedEventArgs e) => NotePopup.IsOpen = true;

    private void CloseNote(object? sender, RoutedEventArgs e)
    {
        if (NotePopup.IsOpen)
        {
            NoteStatus.Text = "Note host: closing requested";
            NotePopup.IsOpen = false;
        }
    }

    private void ToggleMotion(object? sender, RoutedEventArgs e)
    {
        _reduceMotion = !_reduceMotion;
        ApplyMotionPreference();
    }

    private void ApplyMotionPreference()
    {
        NotePopup.IsMotionEnabled = !_reduceMotion;
        Motion.SetIsEnabled(HandoffCard, !_reduceMotion);
        MotionStatus.Text = _reduceMotion ? "Motion: reduced" : "Motion: enabled";
        MotionButton.Content = _reduceMotion ? "Allow motion" : "Reduce motion";
    }

    private async void PlayCard(object? sender, RoutedEventArgs e)
    {
        if (_cardRequest is not null || CardHost.Child is null)
        {
            return;
        }

        using var request = new CancellationTokenSource();
        _cardRequest = request;
        CardStatus.Text = "Card: playing";
        UpdateCardControls();
        try
        {
            var result = await CardFade.PlayAsync(HandoffCard, request.Token);
            var playback = result.WasAnimated ? "Frames played" : "No animation";
            CardStatus.Text = $"Card: {result.Outcome} · {playback}";
        }
        finally
        {
            _cardRequest = null;
            UpdateCardControls();
        }
    }

    private void CancelCard(object? sender, RoutedEventArgs e) => _cardRequest?.Cancel();

    private void ToggleCardMount(object? sender, RoutedEventArgs e)
    {
        if (CardHost.Child is null)
        {
            CardHost.Child = HandoffCard;
            CardStatus.Text = "Card: ready";
        }
        else
        {
            CardHost.Child = null;
            if (_cardRequest is null)
            {
                CardStatus.Text = "Card: unmounted";
            }
        }
        UpdateCardControls();
    }

    private void UpdateCardControls()
    {
        var attached = CardHost.Child is not null;
        var playing = _cardRequest is not null;
        PlayButton.IsEnabled = attached && !playing;
        CancelButton.IsEnabled = attached && playing;
        MountButton.IsEnabled = attached || !playing;
        MountButton.Content = attached ? "Detach card" : "Attach card";
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
