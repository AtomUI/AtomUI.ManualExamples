using AtomUI.Controls;
using Avalonia.Media;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Timeline;

public sealed partial class MainView : UserControl
{
    private bool _loaded;

    public MainView() => InitializeComponent();

    private void ToggleLoaded(object? sender, RoutedEventArgs e)
    {
        _loaded = !_loaded;
        LoadEvent.Content = _loaded ? "Parcel loaded" : "Awaiting loading";
        LoadEvent.IndicatorColor = Brush.Parse(_loaded ? "#16835e" : "#2878d0");
        LoadButton.Content = _loaded ? "Mark waiting" : "Mark loaded";
    }

    private void ChangeAlignment(object? sender, RoutedEventArgs e)
    {
        Dispatch.Mode = Dispatch.Mode == TimelineMode.Start ? TimelineMode.Alternate : TimelineMode.Start;
    }
}
