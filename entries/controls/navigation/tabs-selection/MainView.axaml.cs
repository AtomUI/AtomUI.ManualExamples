using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using OrderTab = AtomUI.Desktop.Controls.TabItem;
using StripItem = AtomUI.Desktop.Controls.TabStripItem;

namespace AtomUI.ManualExamples.Controls.Navigation.TabsSelection;

public sealed partial class MainView : UserControl
{
    private int _nextDraft = 1;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        Cards.SelectionChanged += OnCardSelectionChanged;
        Filters.SelectionChanged += OnStripSelectionChanged;
        Groups.SelectionChanged += OnStripSelectionChanged;

        foreach (var name in new[] { "Overview", "Orders", "Shipping", "Audit logs", "Suppliers", "Settings", "Archive" })
        {
            Cards.Items.Add(NewTab(name));
        }

        Cards.SelectedIndex = 0;
        Filters.SelectedIndex = 0;
        Groups.SelectedIndex = 0;
        ShowExternalContent();
    }

    private void AddCardTab(object? sender, RoutedEventArgs e)
    {
        var item = NewTab($"Draft {_nextDraft++}");
        Cards.Items.Add(item);
        Cards.SelectedItem = item;
    }

    private void CloseSelected(object? sender, RoutedEventArgs e)
    {
        if (Cards.SelectedItem is OrderTab tab)
        {
            Cards.CloseTab(tab);
        }
    }

    private static OrderTab NewTab(string header) => new()
    {
        Header = header,
        Content = $"Hosted page: {header}"
    };

    private void OnCardSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        CardStatus.Text = Cards.SelectedItem is OrderTab item ? $"Selected card: {item.Header}" : "No tab selected";
    }

    private void OnStripSelectionChanged(object? sender, SelectionChangedEventArgs e) => ShowExternalContent();

    private void ShowExternalContent()
    {
        var filter = (Filters.SelectedItem as StripItem)?.Content;
        var group = (Groups.SelectedItem as StripItem)?.Content;
        ExternalContent.Text = $"App content: {filter} / {group}";
    }

    private void NarrowTabs(object? sender, RoutedEventArgs e) => Cards.Width = 340;
    private void WideTabs(object? sender, RoutedEventArgs e) => Cards.Width = 660;

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
