using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Button.SplitActions;

public sealed partial class MainView : UserControl
{
    private int _count;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        Split.Command = new ActionCommand(() => Record("Save draft"));
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        // Avalonia 12.2.1 has no native popup windows in Browser. Use the same
        // popup-layer setup as AtomUI's standalone Browser Gallery host.
        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (property is null)
        {
            throw new InvalidOperationException("The pinned Avalonia Browser popup layer is unavailable.");
        }

        property.SetValue(PreviewLayers, true);
    }

    private void RunMenuAction(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Tag: string action })
        {
            Record(action);
        }
    }

    private void Record(string action) => Result.Text = $"Actions run: {++_count} / {action}";

    private sealed class ActionCommand(Action action) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
    }
}
