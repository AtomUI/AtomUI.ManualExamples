using Avalonia.Controls;
using NumberInput = AtomUI.Desktop.Controls.NumericUpDown;

namespace AtomUI.ManualExamples.Controls.Input.NumericInput;

public sealed partial class MainView : UserControl
{
    private int _cartons = 2;

    public MainView()
    {
        InitializeComponent();
        Quantity.PropertyChanged += (_, change) =>
        {
            if (change.Property == NumberInput.ValueProperty)
            {
                ShowQuantity();
            }
        };
        ShowQuantity();
        ShowSpinState();
    }

    private void ShowQuantity() => QuantityValue.Text = $"Value: {Quantity.Value}";

    private void OnSpin(object? sender, SpinEventArgs e)
    {
        _cartons = Math.Clamp(_cartons + (e.Direction == SpinDirection.Increase ? 1 : -1), 0, 3);
        ShowSpinState();
    }

    private void ShowSpinState()
    {
        var allowed = ValidSpinDirections.None;
        if (_cartons < 3)
        {
            allowed |= ValidSpinDirections.Increase;
        }
        if (_cartons > 0)
        {
            allowed |= ValidSpinDirections.Decrease;
        }

        Spinner.ValidSpinDirection = allowed;
        SpinnerValue.Text = $"Cartons: {_cartons}";
        SpinState.Text = $"Allowed: {allowed}";
    }
}
