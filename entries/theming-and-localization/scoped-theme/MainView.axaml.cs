using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AtomUI.ManualExamples.ThemingAndLocalization.ScopedTheme;

public sealed partial class MainView : UserControl
{
    private static readonly ThemeConfig Purple = new ThemeConfigBuilder()
        .WithToken(nameof(DesignToken.ColorPrimary), "#7D3C98")
        .Build();

    private static readonly ThemeConfig Shadcn = new ThemeConfigBuilder()
        .WithInherit(false)
        .WithLanguage("Shadcn")
        .WithStyle(ShadcnStyles.Nova)
        .WithAppearance(ThemeAppearance.Light)
        .Build();

    private bool _greenBrand;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        PackingTheme.ThemeChanged += (_, _) => UpdatePackingStatus();
        PackingTheme.ThemeChangeFailed += (_, _) => PackingStatus.Text = "Local theme could not be applied.";
        PackingPopup.Opened += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            if (PackingPopup.IsOpen && PackingNote.Focus())
            {
                FocusStatus.Text = "Focus: packing note";
            }
        }, DispatcherPriority.Loaded);
        PackingPopup.Closed += (_, _) =>
        {
            if (PackingTrigger.Focus())
            {
                FocusStatus.Text = "Focus: packing trigger";
            }
        };
    }

    private async void ToggleGlobalBrand(object? sender, RoutedEventArgs e)
    {
        GlobalBrandButton.IsEnabled = false;
        try
        {
            var nextIsGreen = !_greenBrand;
            var result = await Application.Current!.GetThemeManager()!.ApplyAsync(
                Program.Brand(nextIsGreen ? "#12805C" : "#2458D3"));
            if (result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp)
            {
                _greenBrand = nextIsGreen;
                RootStatus.Text = _greenBrand ? "Application brand: Green" : "Application brand: Blue";
            }
        }
        finally
        {
            GlobalBrandButton.IsEnabled = true;
        }
    }

    private void UsePurple(object? sender, RoutedEventArgs e) => PackingTheme.Config = Purple;
    private void UseShadcn(object? sender, RoutedEventArgs e) => PackingTheme.Config = Shadcn;
    private void ClearOverride(object? sender, RoutedEventArgs e) => PackingTheme.Config = null;

    private void UpdatePackingStatus()
    {
        PackingStatus.Text = PackingTheme.Config switch
        {
            var config when ReferenceEquals(config, Purple) => "Local brand: Purple",
            var config when ReferenceEquals(config, Shadcn) => "Local language: Shadcn",
            _ => "Inherits application brand"
        };
    }

    private void OpenPackingNote(object? sender, RoutedEventArgs e) => PackingPopup.IsOpen = true;
    private void ClosePackingNote(object? sender, RoutedEventArgs e) => PackingPopup.IsOpen = false;

    private void HandleNoteKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            PackingPopup.IsOpen = false;
            e.Handled = true;
        }
    }

    private void ReviewQueue(object? sender, RoutedEventArgs e) => QueueStatus.Text = "Review started for ORD-1001.";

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
