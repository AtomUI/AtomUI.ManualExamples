using System.ComponentModel;
using System.Windows.Input;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Button.SaveCommand;

public sealed partial class MainView : UserControl
{
    private readonly SaveState _state = new();

    public MainView()
    {
        InitializeComponent();
        DataContext = _state;
    }

    private async void SelectAntDesign(object? sender, RoutedEventArgs e) =>
        await SelectThemeAsync(ThemeSelection.Of<AntDesignLanguage>(), "Ant Design");

    private async void SelectShadcn(object? sender, RoutedEventArgs e) =>
        await SelectThemeAsync(ThemeSelection.Of<ShadcnLanguage>(), "Shadcn");

    private async Task SelectThemeAsync(ThemeSelection selection, string name)
    {
        var result = await Application.Current!.GetThemeManager()!
            .ApplyAsync(selection.WithAppearance(ThemeAppearance.Light));
        Language.Text = result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp
            ? $"Light / {name}"
            : $"Theme change: {result.Status}";
    }

    private void ToggleLoading(object? sender, RoutedEventArgs e) => _state.IsBusy = !_state.IsBusy;

    private void ToggleLabelStyle(object? sender, RoutedEventArgs e) =>
        StyleTarget.Classes.Set("emphasized-label", !StyleTarget.Classes.Contains("emphasized-label"));

    private void Reset(object? sender, RoutedEventArgs e)
    {
        _state.IsBusy = false;
        _state.Reset();
    }
}

public sealed class SaveState : INotifyPropertyChanged
{
    private readonly SaveCommand _save;
    private int _count;
    private bool _isBusy;

    public SaveState() => _save = new SaveCommand(this);

    public ICommand Save => _save;
    public int Count => _count;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (value != _isBusy)
            {
                _isBusy = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
                _save.NotifyAvailabilityChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Reset() => SetCount(0);

    private void SetCount(int value)
    {
        _count = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
    }

    private sealed class SaveCommand(SaveState owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => !owner.IsBusy;

        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
            {
                owner.SetCount(owner.Count + 1);
            }
        }

        public void NotifyAvailabilityChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
