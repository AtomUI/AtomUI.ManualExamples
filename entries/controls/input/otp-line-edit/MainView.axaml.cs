using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using OtpField = AtomUI.Desktop.Controls.OtpLineEdit;

namespace AtomUI.ManualExamples.Controls.Input.OtpLineEdit;

public sealed partial class MainView : UserControl
{
    private int _completionCount;

    public MainView()
    {
        InitializeComponent();
        Code.PropertyChanged += (_, change) =>
        {
            if (change.Property == OtpField.TextProperty)
            {
                Entered.Text = $"Entered: {Code.Text?.Length ?? 0} / {Code.Length}";
            }
        };
        Characters.PropertyChanged += (_, change) =>
        {
            if (change.Property == OtpField.TextProperty)
            {
                CharacterCount.Text = $"Characters entered: {Characters.Text?.Length ?? 0}";
            }
        };
    }

    private void OnCompleted(object? sender, OtpLineEditCompletedEventArgs e) =>
        Completion.Text = $"Completed events: {++_completionCount} / {e.Text}";

    private void Reset(object? sender, RoutedEventArgs e)
    {
        Code.Text = string.Empty;
        Characters.Text = string.Empty;
        _completionCount = 0;
        Completion.Text = "Completed events: 0";
        Code.Focus();
    }
}
