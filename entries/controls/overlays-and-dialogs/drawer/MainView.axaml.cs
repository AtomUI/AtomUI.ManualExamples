using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.OverlaysAndDialogs.Drawer;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void SelectSecond(object? sender, RoutedEventArgs e) => Selected.Text = "Selected: ORD-1002";

    private void SwitchPanel(object? sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, EditorToggle) && EditorToggle.IsChecked == true)
        {
            NotesToggle.IsChecked = false;
        }
        else if (ReferenceEquals(sender, NotesToggle) && NotesToggle.IsChecked == true)
        {
            EditorToggle.IsChecked = false;
        }
    }

    private void ShowNested(object? sender, RoutedEventArgs e) => Nested.IsOpen = true;
    private void HideNested(object? sender, RoutedEventArgs e) => Nested.IsOpen = false;
    private void CloseDetails(object? sender, RoutedEventArgs e) => OrderDrawer.IsOpen = false;
}
