using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.DateAndTime.Calendar;

public sealed partial class MainView : UserControl
{
    private static readonly DateTime AuditDay = new(2026, 2, 17);

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();

        Solar.Value = Lunar.Value = AuditDay;
        Solar.CellTemplate = new FuncDataTemplate<CalendarCellContext>((cell, _) =>
            cell?.Value.Date == AuditDay
                ? new Avalonia.Controls.TextBlock { Text = "Audit", FontSize = 11 }
                : null);

        Solar.PropertyChanged += (_, change) =>
        {
            if (change.Property == AtomUI.Desktop.Controls.Calendar.ValueProperty)
            {
                ShowState();
            }
        };
        Lunar.PropertyChanged += (_, change) =>
        {
            if (change.Property == LunarCalendar.SelectedLunarDateInfoProperty)
            {
                ShowState();
            }
        };
        ShowState();
    }

    private void HandleMonthClick(object? sender, RoutedEventArgs e)
    {
        Solar.Value = Solar.Value.Month == 3 ? AuditDay : new DateTime(2026, 3, 2);
    }

    private void ShowState()
    {
        MonthButton.Content = Solar.Value.Month == 3 ? "Show February" : "Show March";
        var lunar = Lunar.SelectedLunarDateInfo;
        SolarState.Text = $"Solar: {Solar.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
        LunarState.Text = $"Lunar: month {lunar.LunarMonth}, day {lunar.LunarDay}";
    }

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
