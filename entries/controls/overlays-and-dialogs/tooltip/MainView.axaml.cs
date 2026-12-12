using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using AtomToolTip = AtomUI.Desktop.Controls.ToolTip;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.OverlaysAndDialogs.ToolTip;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    private void ShowKeyboardTip(object? sender, FocusChangedEventArgs e)
    {
        if (e.NavigationMethod == NavigationMethod.Tab)
        {
            AtomToolTip.SetIsOpen(SealHelp, true);
        }
    }

    private void HideKeyboardTip(object? sender, FocusChangedEventArgs e) =>
        AtomToolTip.SetIsOpen(SealHelp, false);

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
