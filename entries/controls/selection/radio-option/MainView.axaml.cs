using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.RadioOption;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        RadioChoices.CheckedItem = StandardRadio;
        RadioChoices.CheckedChanged += (_, _) => ShowSelection();
        Options.SelectionChanged += (_, _) => ShowSelection();
        ShowSelection();
    }

    private void ShowSelection()
    {
        RadioSummary.Text = $"Radio: {(RadioChoices.CheckedItem as ContentControl)?.Content ?? "none"}";
        OptionSummary.Text = $"Option: {(Options.SelectedItem as ContentControl)?.Content ?? "none"}";
    }
}
