using System.Collections.ObjectModel;
using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Tag;

public sealed partial class MainView : UserControl
{
    private readonly ObservableCollection<string> _notices = new() { "Reprint label", "Check seal" };

    public MainView()
    {
        InitializeComponent();
        NoticeList.ItemsSource = _notices;
        Filters.Options = new[]
        {
            new CheckableTagOption { Value = "fragile", Content = "Fragile" },
            new CheckableTagOption { Value = "priority", Content = "Priority" },
            new CheckableTagOption { Value = "local", Content = "Local pickup" }
        };
        Filters.CheckedItems = new object[] { "fragile" };
    }

    private void RemoveNotice(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: string notice } && _notices.Remove(notice))
        {
            NoticeCount.Text = $"Notices: {_notices.Count}";
        }
    }

    private void ShowSelection(object? sender, CheckableTagGroupCheckedChangedEventArgs e)
    {
        SelectedKeys.Text = Filters.CheckedItems is { Count: > 0 } checkedItems
            ? $"Selected keys: {string.Join(", ", checkedItems.Cast<object>())}"
            : "Selected keys: none";
    }
}
