using Avalonia.Controls;
using Avalonia.Interactivity;
using InputBox = Avalonia.Controls.TextBox;

namespace AtomUI.ManualExamples.Controls.Input.TextEdit;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Order.PropertyChanged += (_, change) =>
        {
            if (change.Property == InputBox.TextProperty)
            {
                ShowOrderValue();
            }
        };
        ShowOrderValue();
    }

    private void ShowOrderValue() => OrderValue.Text = $"Text: {Order.Text ?? string.Empty}";

    private void ToggleReferenceEditing(object? sender, RoutedEventArgs e)
    {
        Reference.IsReadOnly = !Reference.IsReadOnly;
        Mode.Content = Reference.IsReadOnly ? "Enable editing" : "Make read-only";
    }

    private void ApplyReference(object? sender, RoutedEventArgs e) => Saved.Text = $"Applied: {Reference.Text}";
}
