using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Button.LinkActivation;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ShowGuide(object? sender, RoutedEventArgs e)
    {
        InfoPanel.IsVisible = true;
        GuideLink.IsVisited = true;
    }
}
