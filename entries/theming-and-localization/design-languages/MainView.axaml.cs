using System.Windows.Input;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;

namespace AtomUI.ManualExamples.ThemingAndLocalization.DesignLanguages;

public sealed partial class MainView : UserControl
{
    private int _count;

    private static IThemeManager ThemeManager => Application.Current!.GetThemeManager()!;
    private static ThemeSelection ActiveSelection => ThemeManager.CurrentSelection ?? ThemePreference.Initial;

    public ICommand SaveCommand { get; }

    public MainView()
    {
        SaveCommand = new SaveDraftCommand(this);
        InitializeComponent();
        DataContext = this;
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ThemeManager.ThemeChanged += OnThemeChanged;
        // AtomUI subscribes during startup only if the initial selection follows the system.
        if (!Program.FollowsSystemAtStartup && Application.Current?.PlatformSettings is { } settings)
        {
            settings.ColorValuesChanged += OnSystemColorsChanged;
        }
        ShowCurrentTheme();
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        ThemeManager.ThemeChanged -= OnThemeChanged;
        if (!Program.FollowsSystemAtStartup && Application.Current?.PlatformSettings is { } settings)
        {
            settings.ColorValuesChanged -= OnSystemColorsChanged;
        }
        base.OnUnloaded(e);
    }

    private void SaveDraft() => SaveCount.Text = $"Saved: {++_count}";

    private async void SelectLanguage(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { Tag: string option })
        {
            return;
        }

        var selection = ActiveSelection;
        var language = option == AntDesignThemes.DaybreakBlue ? "AntDesign" : option;
        var next = ThemeSelection.Of(language).WithoutTheme() with
        {
            Density = selection.Density,
            Appearance = selection.Appearance,
            FollowSystem = selection.FollowSystem
        };
        if (option == AntDesignThemes.DaybreakBlue)
        {
            next = next.WithTheme(option);
        }

        await ApplyAsync(next);
    }

    private async void SelectAppearance(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Tag: string choice })
        {
            var next = choice == "System"
                ? ActiveSelection.FollowSystemAppearance()
                : ActiveSelection.WithAppearance(choice == "Dark" ? ThemeAppearance.Dark : ThemeAppearance.Light);
            await ApplyAsync(next);
        }
    }

    private async void SelectDensity(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Tag: string choice })
        {
            var density = choice == "Compact" ? DesignDensity.Compact : DesignDensity.Default;
            await ApplyAsync(ActiveSelection.WithDensity(density));
        }
    }

    private void SavePreference(object? sender, RoutedEventArgs e)
    {
        PreferenceStatus.Text = ThemePreference.Write(ActiveSelection)
            ? "Preference saved for this browser."
            : "Browser storage is unavailable. Preference saved for this page.";
    }

    private async void RestorePreference(object? sender, RoutedEventArgs e)
    {
        var saved = ThemePreference.Read();
        if (saved is null)
        {
            PreferenceStatus.Text = "Save a preference first.";
            return;
        }

        if (await ApplyAsync(saved))
        {
            PreferenceStatus.Text = "Saved preference restored.";
        }
    }

    private async Task<bool> ApplyAsync(ThemeSelection selection)
    {
        try
        {
            var result = await ThemeManager.ApplyAsync(selection);
            if (result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp)
            {
                ShowCurrentTheme();
                return true;
            }

            if (result.Status == ThemeTransitionStatus.Failed)
            {
                PreferenceStatus.Text = "The theme could not be applied.";
            }
        }
        catch (ThemeSelectionException)
        {
            PreferenceStatus.Text = "This theme choice is unavailable.";
        }

        return false;
    }

    private void OnThemeChanged(object? sender, ThemeChangedEventArgs e) => ShowCurrentTheme();

    private async void OnSystemColorsChanged(object? sender, PlatformColorValues colors)
    {
        if (ActiveSelection is { FollowSystem: true } selection)
        {
            await ApplyAsync(selection);
        }
    }

    private void ShowCurrentTheme()
    {
        if (ThemeManager.CurrentTheme is not { } theme)
        {
            return;
        }

        var language = theme.Language == "AntDesign" ? "Ant Design" : theme.Language;
        var name = ThemeManager.Themes.FirstOrDefault(info => info.Id == theme.ThemeId && !info.IsLanguageDefault)?.Name;
        var label = name is null ? language : $"{language} / {name}";
        ThemeStatus.Text = $"{label} / {theme.Appearance} / {theme.Variant.Density} density";
    }

    private sealed class SaveDraftCommand(MainView owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => owner.SaveDraft();
    }
}
