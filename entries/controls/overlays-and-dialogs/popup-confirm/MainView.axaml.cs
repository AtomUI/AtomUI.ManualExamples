using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.OverlaysAndDialogs.PopupConfirm;

public sealed partial class MainView : UserControl
{
    private int _archiveRuns;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    private void ArchiveDraft(object? sender, RoutedEventArgs e)
    {
        Status.Text = "Draft archived.";
        Count.Text = $"Archive runs: {++_archiveRuns}";
    }

    private void KeepDraft(object? sender, RoutedEventArgs e) => Status.Text = "Draft kept.";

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
