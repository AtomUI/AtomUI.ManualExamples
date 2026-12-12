using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.OverlaysAndDialogs.PopupsAndFlyouts;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        RawPopup.Opened += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            if (RawPopup.IsOpen && Note.Focus())
            {
                FocusState.Text = "Focus: popup note";
            }
        }, DispatcherPriority.Loaded);
        RawPopup.Closed += (_, _) =>
        {
            if (RawAnchor.Focus())
            {
                FocusState.Text = "Focus: popup anchor";
            }
        };
        var flyout = Host.Flyout!;
        flyout.Opened += (_, _) => FocusState.Text = "Flyout open on its host.";
        flyout.Closed += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            if (HostAnchor.Focus())
            {
                FocusState.Text = "Focus: flyout anchor";
            }
        }, DispatcherPriority.Loaded);
    }

    private void OpenPopup(object? sender, RoutedEventArgs e) => RawPopup.IsOpen = true;
    private void ClosePopup(object? sender, RoutedEventArgs e) => RawPopup.IsOpen = false;
    private void CloseFlyout(object? sender, RoutedEventArgs e) => Host.HideFlyout(immediately: false);

    private void NoteKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            RawPopup.IsOpen = false;
            e.Handled = true;
        }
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
