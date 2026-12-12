using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.TextAndImages.Icons;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ChangeSize(object? sender, RoutedEventArgs e)
    {
        var size = Direct.Width == 24 ? 40 : 24;
        foreach (var icon in new Control[] { Direct, Presented, Templated })
        {
            icon.Width = size;
            icon.Height = size;
        }

        SizeLabel.Text = $"{size} DIP";
    }
}
