using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.DesktopWindows.Splash;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void StartLoading(object? sender, RoutedEventArgs e)
    {
        ShowLoading("Checking the local dispatch cache...", 0, isIndeterminate: true);
        StartupStatus.Text = "Waiting for a measurable startup step.";
    }

    private void ReportProgress(object? sender, RoutedEventArgs e)
    {
        ShowLoading("Preparing the dispatch workspace...", 0.65, isIndeterminate: false);
        StartupStatus.Text = "Startup progress is 65%.";
    }

    private void ShowFailure(object? sender, RoutedEventArgs e)
    {
        StartupCard.Message = "The dispatch cache could not be opened.";
        StartupCard.Status = SplashStatus.Error;
        StartupCard.IsVisible = true;
        StartupStatus.Text = "Close the startup card to dismiss the error.";
    }

    private void DismissFailure(object? sender, RoutedEventArgs e)
    {
        StartupCard.IsVisible = false;
        StartupStatus.Text = "Startup card dismissed. Select Start to try again.";
    }

    private void ShowLoading(string message, double progress, bool isIndeterminate)
    {
        StartupCard.Status = SplashStatus.Loading;
        StartupCard.Message = message;
        StartupCard.Progress = progress;
        StartupCard.IsIndeterminate = isIndeterminate;
        StartupCard.IsVisible = true;
    }
}
