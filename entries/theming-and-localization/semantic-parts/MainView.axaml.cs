using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows.Input;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace AtomUI.ManualExamples.ThemingAndLocalization.SemanticParts;

public sealed partial class MainView : UserControl
{
    private int _reviewCount;
    private bool _usesCustomTemplate;

    public MainView()
    {
        ReviewOrder = new ReviewCommand(this);
        InitializeComponent();
        DataContext = this;
        EnableBrowserPopupLayer();
    }

    public ICommand ReviewOrder { get; }

    private async void SelectAntDesign(object? sender, RoutedEventArgs e) =>
        await SelectLanguageAsync(ThemeSelection.Of<AntDesignLanguage>(), "Ant Design");

    private async void SelectShadcn(object? sender, RoutedEventArgs e) =>
        await SelectLanguageAsync(ThemeSelection.Of<ShadcnLanguage>(), "Shadcn");

    private async Task SelectLanguageAsync(ThemeSelection language, string displayName)
    {
        var result = await Application.Current!.GetThemeManager()!
            .ApplyAsync(language.WithAppearance(ThemeAppearance.Light));
        if (result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp)
        {
            LanguageStatus.Text = $"Active language: {displayName}";
        }
        else if (result.Status == ThemeTransitionStatus.Failed)
        {
            LanguageStatus.Text = "Could not apply the design language.";
        }
    }

    private void ToggleContentStyle(object? sender, RoutedEventArgs e) =>
        TargetButton.Classes.Set("review-label", !TargetButton.Classes.Contains("review-label"));

    private void ToggleTemplate(object? sender, RoutedEventArgs e)
    {
        _usesCustomTemplate = !_usesCustomTemplate;
        if (_usesCustomTemplate)
        {
            TargetButton.Theme = (ControlTheme)Resources["ReviewButtonTheme"]!;
        }
        else
        {
            TargetButton.ClearValue(StyledElement.ThemeProperty);
        }

        TemplateStatus.Text = _usesCustomTemplate ? "Uses the custom template" : "Uses the language template";
    }

    private void ReportReviewFocus(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Tag: string label })
        {
            FocusStatus.Text = $"Focus: {label}";
        }
    }

    private void ConfirmReview(object? sender, RoutedEventArgs e) => AddReview("Confirmed");
    private void CancelReview(object? sender, RoutedEventArgs e) =>
        ReviewStatus.Text = $"Reviews: {_reviewCount} · Confirmation canceled";

    private void AddReview(string label) => ReviewStatus.Text = $"Reviews: {++_reviewCount} · {label}";

    // The standalone Browser host uses Avalonia 12.2.1's popup overlay layer.
    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicProperties, typeof(VisualLayerManager))]
    private void EnableBrowserPopupLayer()
    {
        if (!OperatingSystem.IsBrowser())
        {
            return;
        }

        var property = typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pinned Browser popup layer is unavailable.");
        property.SetValue(Layers, true);
    }

    private sealed class ReviewCommand(MainView owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => parameter is string;

        public void Execute(object? parameter)
        {
            if (parameter is string label)
            {
                owner.AddReview(label);
            }
        }
    }
}
