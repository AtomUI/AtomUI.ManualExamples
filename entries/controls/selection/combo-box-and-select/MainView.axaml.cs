using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Controls.Utils;
using Avalonia.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Selection.ComboBoxAndSelect;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        SelectOption[] options =
        [
            new() { Header = "North dock", ItemKey = "north" },
            new() { Header = "East dock", ItemKey = "east" },
            new() { Header = "West annex", ItemKey = "west" },
        ];
        Picker.OptionsSource = options;
        Picker.SelectedOption = options[0];
        Picker.Filter = ValueFilterFactory.BuildFilter(ValueFilterMode.Contains);
        Picker.FilterValueSelector = Select.HeaderFilterPropertySelector;

        Combo.PropertyChanged += (_, _) => ShowState();
        Picker.PropertyChanged += (_, _) => ShowState();
        ShowState();
    }

    private void ShowState()
    {
        EditText.Text = $"Text: {Display(Combo.Text)}";
        ComboSelection.Text = $"Selected: {(Combo.SelectedItem as ContentControl)?.Tag ?? "none"}";
        FilterText.Text = $"Search: {Display(Picker.FilterValue)}";
        SelectSelection.Text = $"Selected: {Picker.SelectedOption?.ItemKey?.ToString() ?? "none"}";
        SourceCount.Text = $"Source items: {Combo.Items.Count} / {Picker.OptionsSource?.Count() ?? 0}";
    }

    private static string Display(object? value) =>
        string.IsNullOrEmpty(value?.ToString()) ? "none" : value.ToString()!;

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
