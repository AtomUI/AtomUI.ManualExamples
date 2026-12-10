using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.ManualExamples.Controls.Button.FloatScroll;

public sealed partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        for (var index = 1; index <= 18; index++)
        {
            Rows.Children.Add(new Border
            {
                Height = 42,
                Padding = new Thickness(12, 0),
                Background = new SolidColorBrush(Color.Parse("#ECEEF1")),
                Child = new TextBlock
                {
                    Text = $"Order {index:00}",
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = new SolidColorBrush(Color.Parse("#263045"))
                }
            });
        }

        Help.Command = new ActionCommand(() => LastAction.Text = "Order help");
        Search.Command = new ActionCommand(() => RunGroupAction("Find an order"));
        Copy.Command = new ActionCommand(() => RunGroupAction("Copy order number"));
        Orders.ScrollChanged += (_, _) => ScrollStatus.Text = $"Scroll offset: {Orders.Offset.Y:F0} DIP";
    }

    private void RunGroupAction(string action)
    {
        LastAction.Text = action;
        Actions.IsOpen = false;
    }

    private sealed class ActionCommand(Action action) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
    }
}
