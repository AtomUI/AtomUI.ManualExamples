using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Navigation.BreadcrumbPath;

public sealed partial class MainView : UserControl
{
    private static readonly string[] Locations = ["Orders", "Shipping", "ORD-1001"];
    private int _depth;

    public MainView()
    {
        InitializeComponent();
        ShowLocation(Locations.Length - 1);
    }

    private void GoToAncestor(object? sender, BreadcrumbNavigateEventArgs e)
    {
        if (e.BreadcrumbItem.NavigateContext is int ancestor && ancestor >= 0 && ancestor < _depth)
        {
            ShowLocation(ancestor);
        }
    }

    private void OpenOrder(object? sender, RoutedEventArgs e) => ShowLocation(Locations.Length - 1);

    private void ShowLocation(int depth)
    {
        _depth = depth;
        PathBar.Items.Clear();
        for (var index = 0; index <= depth; index++)
        {
            PathBar.Items.Add(new BreadcrumbItem
            {
                Content = Locations[index],
                NavigateContext = index < depth ? index : null
            });
        }

        LocationLabel.Text = $"Current page: {Locations[depth]}";
    }
}
