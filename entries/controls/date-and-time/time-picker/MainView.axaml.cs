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

        Pickup.SelectedTime = new TimeSpan(9, 0, 0);
        Window.RangeStartSelectedTime = new TimeSpan(13, 0, 0);
        Window.RangeEndSelectedTime = new TimeSpan(15, 0, 0);
        Pickup.PropertyChanged += (_, change) =>
        {
            if (change.Property == AtomUI.Desktop.Controls.TimePicker.SelectedTimeProperty)
            {
                ShowState();
            }
        };
        Window.PropertyChanged += (_, change) =>
        {
            if (change.Property == RangeTimePicker.RangeStartSelectedTimeProperty ||
                change.Property == RangeTimePicker.RangeEndSelectedTimeProperty)
            {
                ShowState();
            }
        };
        ShowState();
    }

    private void ShowState()
    {
        PickupState.Text = $"Confirmed pickup: {Describe(Pickup.SelectedTime)}";
        WindowState.Text = $"Confirmed window: {Describe(Window.RangeStartSelectedTime)} to {Describe(Window.RangeEndSelectedTime)}";
    }

    private static string Describe(TimeSpan? time) => time?.ToString(@"hh\:mm", CultureInfo.InvariantCulture) ?? "none";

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
