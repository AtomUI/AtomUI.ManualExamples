using AtomUI.Controls.Data;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ListsAndTrees.ListBox;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Queues.ItemsSource = new ListItemData[]
        {
            new() { ItemKey = "north-dock", Content = "North dock" },
            new() { ItemKey = "overflow-dock", Content = "Overflow dock (paused)", IsEnabled = false },
            new() { ItemKey = "east-dock", Content = "East dock" },
            new() { ItemKey = "returns", Content = "Returns" }
        };
    }

    private void ReadSelection(object? sender, SelectionChangedEventArgs e)
    {
        Current.Text = Queues.SelectedItem is IListItemData item
            ? $"Selected queue: {item.ItemKey}"
            : "Selected queue: none";
    }
}
