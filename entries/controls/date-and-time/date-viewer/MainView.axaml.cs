using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.DateAndTime.DateViewer;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        var first = new DateTime(2026, 12, 1);
        var last = new DateTime(2026, 12, 15);
        Day.DisplayDate = Window.DisplayDate = first;
        Day.MinDate = Window.MinDate = first;
        Day.MaxDate = Window.MaxDate = last;
        Day.Value = new DateTime(2026, 12, 3);
        Window.Value = new DateViewerRange(new DateTime(2026, 12, 5), new DateTime(2026, 12, 8));
        Day.ValueChanged += (_, _) => ShowState();
        Window.ValueChanged += (_, _) => ShowState();
        ShowState();
    }

    private void ShowState()
    {
        SelectedDay.Text = $"Pickup day: {Describe(Day.Value)}";
        SelectedWindow.Text = $"Window: {Describe(Window.Value?.Start)} to {Describe(Window.Value?.End)}";
    }

    private static string Describe(DateTime? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "none";
}
