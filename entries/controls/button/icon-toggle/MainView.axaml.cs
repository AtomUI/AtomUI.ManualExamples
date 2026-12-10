using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.ManualExamples.Controls.Button.IconToggle;

public sealed partial class MainView : UserControl
{
    private readonly IconState _state = new();

    public MainView()
    {
        InitializeComponent();
        DataContext = _state;
    }

    private void Refresh(object? sender, RoutedEventArgs e) => _state.RecordRefresh();

    private void ToggleAvailability(object? sender, RoutedEventArgs e) => _state.ToggleRefreshEnabled();
}

public sealed class IconState : INotifyPropertyChanged
{
    private bool _isPinned;

    public bool IsPinned
    {
        get => _isPinned;
        set
        {
            if (value == _isPinned)
            {
                return;
            }

            _isPinned = value;
            Notify(nameof(IsPinned));
            Notify(nameof(PinLabel));
        }
    }

    public int RefreshCount { get; private set; }
    public bool RefreshEnabled { get; private set; } = true;
    public string PinLabel => IsPinned ? "Order pinned" : "Order not pinned";

    public event PropertyChangedEventHandler? PropertyChanged;

    public void RecordRefresh()
    {
        RefreshCount++;
        Notify(nameof(RefreshCount));
    }

    public void ToggleRefreshEnabled()
    {
        RefreshEnabled = !RefreshEnabled;
        Notify(nameof(RefreshEnabled));
    }

    private void Notify(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
