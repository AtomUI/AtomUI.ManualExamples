using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Layout.Separator;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void MoveTitle(object? sender, RoutedEventArgs e) =>
        Heading.TitlePosition = Heading.TitlePosition == SeparatorTitlePosition.Center
            ? SeparatorTitlePosition.Left
            : SeparatorTitlePosition.Center;
}
