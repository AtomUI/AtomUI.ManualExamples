using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.ContentDisplay.Descriptions;

public sealed partial class MainView : UserControl
{
    private readonly AtomUI.Desktop.Controls.DescriptionItem _carrier = new()
    {
        Label = "Carrier", Content = "Harbor Express"
    };

    public MainView()
    {
        InitializeComponent();
        UpdateSummary();
    }

    private void HandleCarrierClick(object? sender, RoutedEventArgs e)
    {
        if (!Details.Items.Remove(_carrier))
        {
            Details.Items.Insert(2, _carrier);
        }
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        CarrierButton.Content = Details.Items.Contains(_carrier) ? "Remove carrier" : "Add carrier";
        FieldCount.Text = $"{Details.Items.Count} fields";
    }

    private void ChangeWidth(object? sender, RoutedEventArgs e)
    {
        var narrow = Details.MaxWidth == 560;
        Details.MaxWidth = narrow ? 260 : 560;
        Details.ColumnInfo = new ResponsiveInt(narrow ? 1 : 2);
        WidthButton.Content = narrow ? "Wide layout" : "Narrow layout";
    }
}
