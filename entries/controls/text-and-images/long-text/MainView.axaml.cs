using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.TextAndImages.LongText;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    private void ResizeText(object? sender, RoutedEventArgs e)
    {
        var wide = Clipped.Width == 200;
        var width = wide ? 400 : 200;
        Marquee.Width = width;
        Clipped.Width = width;
        WidthLabel.Text = $"{width} DIP";
        ResizeButton.Content = wide ? "Narrow text" : "Widen text";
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
