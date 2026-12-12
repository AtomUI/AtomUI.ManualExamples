using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Layout.SplitView;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Sidebar.PropertyChanged += (_, change) =>
        {
            if (change.Property == Avalonia.Controls.SplitView.IsPaneOpenProperty ||
                change.Property == Avalonia.Controls.SplitView.DisplayModeProperty)
            {
                ShowState();
            }
        };
    }

    private void TogglePane(object? sender, RoutedEventArgs e) => Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;

    private void SwitchMode(object? sender, RoutedEventArgs e)
    {
        Sidebar.DisplayMode = Sidebar.DisplayMode == SplitViewDisplayMode.Inline
            ? SplitViewDisplayMode.Overlay
            : SplitViewDisplayMode.Inline;
    }

    private void UpdateWidth(object? sender, SizeChangedEventArgs e) => ShowState();

    private void ShowState()
    {
        var pane = Sidebar.IsPaneOpen ? "open" : "closed";
        State.Text = $"{Sidebar.DisplayMode} / {pane} / Content: {OrderContent.Bounds.Width:0} DIP";
    }
}
