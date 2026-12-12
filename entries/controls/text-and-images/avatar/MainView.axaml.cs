using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.ManualExamples.Controls.TextAndImages.Avatar;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Avalonia 12.2.1 has no native popup windows in Browser. Use the same
        // popup-layer setup as AtomUI's standalone Browser Gallery host.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (property is null)
        {
            throw new InvalidOperationException("The pinned Avalonia Browser popup layer is unavailable.");
        }

        property.SetValue(Layers, true);
    }
}
