using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.ManualExamples.Controls.DateAndTime.TimePicker;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        Pickup.SelectedTime = new TimeOnly(9, 0);
        Window.SelectedRange = new TimeRange(new TimeOnly(13, 0), new TimeOnly(15, 0));
        Pickup.PropertyChanged += (_, change) =>
        {
            if (change.Property == AtomUI.Desktop.Controls.TimePicker.SelectedTimeProperty)
            {
                ShowState();
            }
        };
        Window.PropertyChanged += (_, change) =>
        {
            if (change.Property == RangeTimePicker.SelectedRangeProperty)
            {
                ShowState();
            }
        };
        ShowState();
    }

    private void ShowState()
    {
        PickupState.Text = $"Confirmed pickup: {Describe(Pickup.SelectedTime)}";
        WindowState.Text = $"Confirmed window: {Describe(Window.SelectedRange?.Start)} to {Describe(Window.SelectedRange?.End)}";
    }

    private static string Describe(TimeOnly? time) => time?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "none";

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
