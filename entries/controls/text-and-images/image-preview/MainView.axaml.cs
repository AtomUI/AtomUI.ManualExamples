using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.ManualExamples.Controls.TextAndImages.ImagePreview;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        var front = CreateItem("parcel-front.png", "Parcel front");
        var side = CreateItem("parcel-side.png", "Parcel side");
        Single.ItemsSource = new[] { front };
        Group.ItemsSource = new[] { front, side };
    }

    private static ImagePreviewItem CreateItem(string file, string title)
    {
        var uri = new Uri($"avares://AtomUI.ManualExamples.Controls.TextAndImages.ImagePreview/Assets/{file}");
        return new ImagePreviewItem(new AssetImageSource(uri)) { Title = title };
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
