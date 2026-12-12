using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.CardAndGroupBox;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ToggleNotes(object? sender, RoutedEventArgs e)
    {
        Notes.IsVisible = !Notes.IsVisible;
        NotesButton.Content = Notes.IsVisible ? "Hide notes" : "Show notes";
    }

    private void MarkReviewed(object? sender, RoutedEventArgs e) => Status.Text = "Review complete";

    private void MoveTitle(object? sender, RoutedEventArgs e)
    {
        Checklist.HeaderTitlePosition = Checklist.HeaderTitlePosition == GroupBoxTitlePosition.Left
            ? GroupBoxTitlePosition.Center
            : GroupBoxTitlePosition.Left;
        Checklist.InvalidateVisual();
    }
}
