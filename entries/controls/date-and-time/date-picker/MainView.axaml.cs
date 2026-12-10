using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.Controls.Primitives;

namespace AtomUI.ManualExamples.Controls.DateAndTime.DatePicker;

public sealed partial class MainView : UserControl
{
    private static readonly (string Key, DateOnly OrderDate)[] Orders =
    [
        ("ORD-1001", new DateOnly(2026, 12, 1)),
        ("ORD-1002", new DateOnly(2026, 12, 3)),
        ("ORD-1003", new DateOnly(2026, 12, 8)),
    ];

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        Single.PickerDisplayDate = Dates.PickerDisplayDate = new DateTime(2026, 12, 1);
        Single.SelectedDateTime = new DateTime(2026, 12, 1);
        Single.PropertyChanged += (_, change) =>
        {
            if (change.Property == AtomUI.Desktop.Controls.DatePicker.SelectedDateTimeProperty)
            {
                ShowState();
            }
        };
        Dates.PropertyChanged += (_, change) =>
        {
            if (change.Property == RangeDatePicker.RangeStartSelectedDateProperty ||
                change.Property == RangeDatePicker.RangeEndSelectedDateProperty)
            {
                Dispatcher.UIThread.Post(ShowState);
            }
        };
        ShowState();
    }

    private void ClearRange(object? sender, RoutedEventArgs args) => Dates.Clear();

    private void ShowState()
    {
        SelectedDay.Text = $"Single date: {Describe(Single.SelectedDateTime)}";
        var start = Dates.RangeStartSelectedDate;
        var end = Dates.RangeEndSelectedDate;
        Confirmed.Text = $"Confirmed: {Describe(start)} to {Describe(end)}";
        if (start.HasValue != end.HasValue)
        {
            return;
        }

        var matches = Orders.Where(order =>
            (start is null || order.OrderDate >= DateOnly.FromDateTime(start.Value)) &&
            (end is null || order.OrderDate <= DateOnly.FromDateTime(end.Value)))
            .Select(order => order.Key).ToArray();
        Results.Text = $"Orders ({matches.Length}): {string.Join(", ", matches)}";
    }

    private static string Describe(DateTime? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "none";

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
