using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.LoadingAndFeedback.Alert;

public sealed partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private void ShowInstructions(object? sender, RoutedEventArgs e)
    {
        Instructions.IsVisible = true;
    }

    private void DismissWarning(object? sender, EventArgs e)
    {
        Warning.IsVisible = false;
        Restore.IsVisible = true;
    }

    private void RestoreWarning(object? sender, RoutedEventArgs e)
    {
        Warning.IsVisible = true;
        Restore.IsVisible = false;
    }
}
