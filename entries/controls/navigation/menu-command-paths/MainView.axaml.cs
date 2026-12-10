using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using MenuEntry = AtomUI.Desktop.Controls.MenuItem;

namespace AtomUI.ManualExamples.Controls.Navigation.MenuCommandPaths;

public sealed partial class MainView : UserControl
{
    private int _count;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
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

    private void RunMenuAction(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuEntry { Header: string action })
        {
            Result.Text = $"Actions run: {++_count} / {action}";
        }
    }
    private void RunContextAction(object? sender, RoutedEventArgs e)
    {
        RunMenuAction(sender, e);
        // Return to the context target after the menu selection closes.
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            OrderRow.Focus();
            if (OrderRow.IsFocused)
            {
                Result.Text += " / Focus returned to ORD-1001";
            }
        });
    }
}
