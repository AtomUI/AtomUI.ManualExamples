using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.ToggleSwitch;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Alerts.IsCheckedChanged += (_, _) => ShowState();
        ShowState();
    }

    private void ShowState() => Summary.Text = $"Email alerts: {(Alerts.IsChecked == true ? "enabled" : "disabled")}";
}
