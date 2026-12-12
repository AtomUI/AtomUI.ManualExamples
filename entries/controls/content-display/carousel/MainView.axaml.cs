using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Carousel;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void SetAutoPlay(object? sender, RoutedEventArgs e)
    {
        Slides.IsAutoPlay = AutoPlay.IsChecked == true;
    }
}
