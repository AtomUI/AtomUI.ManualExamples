using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AtomTour = AtomUI.Desktop.Controls.Tour;

namespace AtomUI.ManualExamples.Controls.LoadingAndFeedback.Tour;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        FindStep.Target = FilterTarget;
        ReviewStep.Target = ReviewTarget;
        SaveStep.Target = SaveTarget;
        Guide.PropertyChanged += (_, e) =>
        {
            if (e.Property == AtomTour.IsOpenProperty || e.Property == AtomTour.CurrentIndexProperty)
            {
                TourState.Text = Guide.IsOpen
                    ? $"Tour open · step {Guide.CurrentIndex + 1} of {Guide.StepCount}"
                    : $"Tour closed · next start is step {Guide.CurrentIndex + 1}";
            }
        };
    }

    private void StartTour(object? sender, RoutedEventArgs e)
    {
        Guide.ResetState();
        Guide.Indicator = TextSteps.IsChecked == true
            ? new TextTourIndicator()
            : new DefaultTourIndicator();
        Guide.IsOpen = true;
    }

    private void FindOrder(object? sender, RoutedEventArgs e) =>
        OrderStatus.Text = "ORD-1001 found at Dock B.";

    private void ReviewSeal(object? sender, RoutedEventArgs e) =>
        OrderStatus.Text = "Seal reviewed for ORD-1001.";

    private void SaveDispatch(object? sender, RoutedEventArgs e) =>
        OrderStatus.Text = "Dispatch saved for ORD-1001.";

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
