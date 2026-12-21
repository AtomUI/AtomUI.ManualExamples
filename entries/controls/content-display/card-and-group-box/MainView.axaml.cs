using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.CardAndGroupBox;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void HandleModeClick(object? sender, RoutedEventArgs e)
    {
        Layouts.IsVisible = !Layouts.IsVisible;
        Review.IsVisible = !Layouts.IsVisible;
        ModeButton.Content = Layouts.IsVisible ? "Back to review" : "Grid and tabs";
    }

    private bool _isWide;

    private void HandleWidthClick(object? sender, RoutedEventArgs e)
    {
        _isWide = !_isWide;
        Stations.ColumnDefinitions = new ColumnDefinitions(_isWide ? "2*,*" : "*,*");
    }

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
    }
}
