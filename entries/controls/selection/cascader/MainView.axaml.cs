using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.Cascader;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        PopupPicker.OptionsSource = CreateAreas();
        InlinePicker.OptionsSource = CreateAreas();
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

    private void ShowPaths()
    {
        PopupPath.Text = $"Dropdown path: {Describe(PopupPicker.SelectedOption)}";
        InlinePath.Text = $"Inline path: {Describe(InlinePicker.SelectedOption)}";
    }

    private static string Describe(ICascaderOption? option) => option is null
        ? "none"
        : $"{option.ParentNode?.Header} / {option.Header}";

    private static ICascaderOption[] CreateAreas() =>
    [
        new CascaderOption
        {
            Header = "Coastal", Value = "coastal",
            Children =
            [
                new CascaderOption { Header = "Harbor", Value = "harbor" },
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
        // Match the standalone AtomUI Browser Gallery host for Avalonia 12.2.1.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }
}
