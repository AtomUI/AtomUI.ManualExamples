using AtomUI.Controls;
using Avalonia.Platform;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.TextAndImages.AsyncImage;

public sealed partial class MainView : UserControl
{
    private static readonly Uri FrontUri = new("avares://AtomUI.ManualExamples.Controls.TextAndImages.AsyncImage/Assets/parcel-front.png");
    private static readonly Uri SideUri = new("avares://AtomUI.ManualExamples.Controls.TextAndImages.AsyncImage/Assets/parcel-side.png");

    public MainView()
    {
        InitializeComponent();
        Preview.Source = new AssetImageSource(FrontUri);
    }

    private void LoadSlowly(object? sender, RoutedEventArgs e)
    {
        SourceLabel.Text = "Front view · delayed stream";
        Preview.Source = new StreamImageSource(async cancellationToken =>
        {
            await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken);
            return AssetLoader.Open(FrontUri);
        }, displayName: "parcel-front.png");
    }

    private void FailDecoding(object? sender, RoutedEventArgs e)
    {
        SourceLabel.Text = "Invalid sample bytes";
        Preview.Source = new BytesImageSource("invalid image bytes"u8.ToArray());
    }

    private void LoadSide(object? sender, RoutedEventArgs e)
    {
        SourceLabel.Text = "Side view";
        Preview.Source = new AssetImageSource(SideUri);
    }

    private void Retry(object? sender, RoutedEventArgs e) => Preview.Reload();
}
