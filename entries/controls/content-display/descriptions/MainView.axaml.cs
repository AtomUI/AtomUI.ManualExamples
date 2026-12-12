using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Descriptions;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ChangeWidth(object? sender, RoutedEventArgs e)
    {
        var narrow = Details.MaxWidth == 560;
        Details.MaxWidth = narrow ? 260 : 560;
        Details.ColumnInfo = new ResponsiveInt(narrow ? 1 : 2);
        WidthButton.Content = narrow ? "Wide layout" : "Narrow layout";
    }
}
