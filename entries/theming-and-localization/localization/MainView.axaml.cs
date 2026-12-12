using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.ThemingAndLocalization.Localization;

public sealed partial class MainView : UserControl
{
    private static readonly DateTime DispatchTime = new(2026, 12, 10, 14, 35, 0);
    private const decimal OrderTotalUsd = 123456.50m;

    private ILanguageManager? _languages;
    private FlowDirectionSettings? _direction;

    public MainView()
    {
        InitializeComponent();
        EnableBrowserPopupLayer();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var application = Application.Current!;
        var languages = application.GetLanguageManager()!;
        var direction = application.GetFlowDirectionSettings();
        _languages = languages;
        _direction = direction;
        languages.LanguageChanged += OnLanguageChanged;
        direction.PropertyChanged += OnDirectionChanged;
        FormatOrder(languages.Current);
        OrderPane.FlowDirection = direction.EffectiveDirection;
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        DetailsPopup.IsOpen = false;
        if (_languages is { } languages)
        {
            languages.LanguageChanged -= OnLanguageChanged;
            _languages = null;
        }
        if (_direction is { } direction)
        {
            direction.PropertyChanged -= OnDirectionChanged;
            _direction = null;
        }
        base.OnUnloaded(e);
    }

    private void SelectLanguage(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Tag: string tag })
        {
            _languages?.ChangeLanguage(LanguageTag.Parse(tag));
        }
    }

    private void FollowLanguage(object? sender, RoutedEventArgs e) => SetDirection(FlowDirectionMode.FollowLanguage);
    private void UseLeftToRight(object? sender, RoutedEventArgs e) => SetDirection(FlowDirectionMode.LeftToRight);
    private void UseRightToLeft(object? sender, RoutedEventArgs e) => SetDirection(FlowDirectionMode.RightToLeft);

    private void SetDirection(FlowDirectionMode mode)
    {
        if (_direction is { } direction)
        {
            direction.Mode = mode;
        }
    }

    private void OnDirectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FlowDirectionSettings.EffectiveDirection) && _direction is { } direction)
        {
            OrderPane.FlowDirection = direction.EffectiveDirection;
        }
    }

    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e) => FormatOrder(_languages!.Current);

    private void FormatOrder(LanguageState state)
    {
        var culture = state.FormattingCulture;
        ShipDate.Text = DispatchTime.ToString("d", culture);
        ShipTime.Text = DispatchTime.ToString("t", culture);
        Amount.Text = $"{OrderTotalUsd.ToString("N2", culture)} USD";
        LocaleStatus.Text = $"Language {state.CurrentLanguage} · Format {culture.Name}";
    }

    private void SelectOrders(object? sender, RoutedEventArgs e) => NavigationStatus.IsVisible = true;
    private void OpenDetails(object? sender, RoutedEventArgs e) => DetailsPopup.IsOpen = true;
    private void CloseDetails(object? sender, RoutedEventArgs e) => DetailsPopup.IsOpen = false;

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
