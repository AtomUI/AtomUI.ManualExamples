using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Selection.CheckBox;

public sealed partial class MainView : UserControl
{
    private readonly CheckBoxOption[] _options =
    [
        new() { Content = "Count items" },
        new() { Content = "Wrap goods" },
        new() { Content = "Seal carton" },
    ];

    public MainView()
    {
        InitializeComponent();
        Tasks.ItemsSource = _options;
        Tasks.CheckedItems = new[] { _options[0] };
        Tasks.CheckedChanged += (_, _) => ShowSelection();
        ShowSelection();
    }

    private void ToggleAll(object? sender, RoutedEventArgs e)
    {
        Tasks.CheckedItems = Tasks.CheckedItems?.Count == _options.Length
            ? Array.Empty<CheckBoxOption>()
            : _options.ToArray();
    }

    private void ShowSelection()
    {
        var chosen = Tasks.CheckedItems?.Cast<CheckBoxOption>()
            .Select(item => item.Content?.ToString()).ToArray() ?? [];
        All.IsChecked = chosen.Length == 0 ? false : chosen.Length == _options.Length ? true : null;
        Summary.Text = $"Checked: {(chosen.Length == 0 ? "none" : string.Join(", ", chosen))}";
    }
}
