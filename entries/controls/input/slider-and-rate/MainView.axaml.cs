using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.ManualExamples.Controls.Input.SliderAndRate;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        Priority.Marks =
        [
            new SliderMark("0", 0), new SliderMark("20", 20), new SliderMark("40", 40),
            new SliderMark("60", 60), new SliderMark("80", 80), new SliderMark("100", 100)
        ];
        Priority.PropertyChanged += (_, change) =>
        {
            if (change.Property == RangeBase.ValueProperty)
            {
                ShowPriority();
            }
        };
        Review.ValueChanged += (_, _) => ShowRating();
        ShowPriority();
        ShowRating();
    }

    private void ShowPriority() => PriorityValue.Text = $"Priority: {Priority.Value:F0}";

    private void ShowRating() => ReviewValue.Text = $"Rating: {Review.Value:0.#} / 5";
}
