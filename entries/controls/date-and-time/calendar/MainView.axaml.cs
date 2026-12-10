using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Globalization;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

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

        Solar.ValueChanged += (_, _) => ShowState();
        Lunar.PropertyChanged += (_, change) =>
        {
            if (change.Property == LunarCalendar.SelectedLunarDateInfoProperty)
            {
                ShowState();
            }
        };
        ShowState();
    }

    private void ShowState()
    {
        var lunar = Lunar.SelectedLunarDateInfo;
        SolarState.Text = $"Solar: {Solar.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
        LunarState.Text = $"Lunar: month {lunar.LunarMonth}, day {lunar.LunarDay}";
    }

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
