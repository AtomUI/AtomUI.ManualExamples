using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using MentionInput = AtomUI.Desktop.Controls.Mentions;

namespace AtomUI.ManualExamples.Controls.Input.Mentions;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
        Note.TriggerPrefix = ["@"];
        Note.OptionsSource =
        [
            new MentionOption { Header = "Amy Chen", Value = "amy" },
            new MentionOption { Header = "Alex Reed", Value = "alex" },
            new MentionOption { Header = "Dana Wells", Value = "dana" },
        ];
        Note.PropertyChanged += (_, change) =>
        {
            if (change.Property == MentionInput.ValueProperty)
            {
                ShowCurrent();
            }
        };
        ShowCurrent();
    }

    private void ShowCurrent() => Current.Text = $"Text: {Note.Value}";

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
