using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Media;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AtomTextBlock = AtomUI.Desktop.Controls.TextBlock;

namespace AtomUI.ManualExamples.Controls.OverlaysAndDialogs.DialogAndMessageBox;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    private async void OpenDialog(object? sender, RoutedEventArgs e)
    {
        var attempts = 0;
        var note = new AtomTextBlock
        {
            Text = "Confirm the Dock B handoff for ORD-1001.",
            TextWrapping = TextWrapping.Wrap
        };
        var options = new DialogOptions
        {
            PlacementTarget = DialogAnchor,
            DialogHostType = DialogHostType.Overlay,
            Title = "Dispatch handoff",
            HostMinWidth = 370,
            StandardButtons = DialogStandardButton.Cancel | DialogStandardButton.Ok,
            DefaultStandardButton = DialogStandardButton.Ok,
            BeforeCloseAsync = async context =>
            {
                if (context.DialogCode != DialogCode.Accepted)
                {
                    return true;
                }

                context.Dialog.IsConfirmLoading = true;
                try
                {
                    await Task.Delay(450, context.CancellationToken);
                    if (++attempts == 1)
                    {
                        note.Text = "Seal check pending. Press OK again to retry.";
                        return false;
                    }

                    return true;
                }
                finally
                {
                    context.Dialog.IsConfirmLoading = false;
                }
            }
        };

        ResultText.Text = "Result: awaiting dialog";
        var result = await Dialog.ShowDialogModalAsync(note, null, options);
        ResultText.Text = $"Dialog result: {result ?? "none"}";
    }

    private async void OpenMessageBox(object? sender, RoutedEventArgs e)
    {
        var options = new MessageBoxOptions
        {
            PlacementTarget = MessageAnchor,
            HostType = DialogHostType.Overlay,
            Title = "Dispatch handoff",
            Type = MessageBoxKind.Confirm,
            StandardButtons = DialogStandardButton.Ok | DialogStandardButton.Cancel,
            OkButtonText = "Handoff complete",
            CancelButtonText = "Keep pending"
        };
        ResultText.Text = "Result: awaiting message box";
        var result = await MessageBox.ShowMessageBoxModalAsync(
            new AtomTextBlock { Text = "Has ORD-1001 reached Dock B?", TextWrapping = TextWrapping.Wrap },
            null, options);
        ResultText.Text = $"Message box result: {result ?? "none"}";
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.2.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
