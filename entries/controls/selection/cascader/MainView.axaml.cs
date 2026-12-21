using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Selection.Cascader;

public sealed partial class MainView : UserControl
{
    private bool _isEastDock;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        PopupPicker.OptionsSource = CreateAreas();
        UpdateInlineOptions();
        PopupPicker.PropertyChanged += (_, change) =>
        {
            if (change.Property == AtomUI.Desktop.Controls.Cascader.SelectedOptionProperty)
            {
                ShowPaths();
            }
        };
        InlinePicker.PropertyChanged += (_, change) =>
        {
            if (change.Property == CascaderView.SelectedOptionProperty)
            {
                ShowPaths();
            }
        };
        ShowPaths();
    }

    private void HandleRouteClick(object? sender, RoutedEventArgs e)
    {
        _isEastDock = !_isEastDock;
        // Replace the source as a unit. An old leaf cannot identify a row in the new tree.
        InlinePicker.SelectedOption = null;
        UpdateInlineOptions();
        RouteButton.Content = _isEastDock ? "Restore Harbor" : "Use East dock";
        ShowPaths();
    }

    private void UpdateInlineOptions()
    {
        var areas = CreateAreas(_isEastDock);
        InlinePicker.OptionsSource = areas;
        FirstStop.DataContext = areas[0].Children.First();
    }

    private void ShowPaths()
    {
        PopupPath.Text = $"Dropdown path: {Describe(PopupPicker.SelectedOption)}";
        InlinePath.Text = $"Inline path: {Describe(InlinePicker.SelectedOption)}";
    }

    private static string Describe(ICascaderOption? option) => option is null
        ? "none"
        : $"{option.ParentNode?.Header} / {option.Header}";

    private static ICascaderOption[] CreateAreas(bool eastDock = false) =>
    [
        new BindableCascaderOption
        {
            Header = "Coastal", Value = "coastal",
            Children =
            [
                new BindableCascaderOption
                {
                    Header = eastDock ? "East dock" : "Harbor",
                    Value = eastDock ? "east" : "harbor"
                },
                new CascaderOption { Header = "Riverside", Value = "riverside" },
            ],
        },
        new CascaderOption
        {
            Header = "Inland", Value = "inland",
            Children = [new CascaderOption { Header = "Hilltop", Value = "hilltop" }],
        },
    ];

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.2.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
