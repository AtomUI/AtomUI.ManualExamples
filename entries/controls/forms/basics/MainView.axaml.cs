using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.ManualExamples.Controls.Forms.Basics;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        OrderForm.InitialValues = new FormValues
        {
            ["name"] = "Office supplies",
            ["note"] = "Check quantities"
        };
        OrderForm.Reset();
        ActionStatus.Text = "Draft loaded";
    }

    private void OnSubmitted(object? sender, FormSubmittedEventArgs e)
    {
        ActionStatus.Text = "Draft submitted";
        SubmittedValues.Text = $"Last submission: {e.Values["name"]} · {e.Values["note"]}";
    }

    private void OnSubmitFailed(object? sender, FormValidateReport e)
    {
        ActionStatus.Text = "Check the order name";
        OrderName.Focus();
    }

    private void OnResetCompleted(object? sender, EventArgs e)
    {
        ActionStatus.Text = "Initial values restored";
    }
}
