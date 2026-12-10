using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using InputBox = Avalonia.Controls.TextBox;

namespace AtomUI.ManualExamples.Controls.Input.SearchEdit;

public sealed partial class MainView : UserControl
{
    private static readonly string[] Orders = ["ORD-1001 / Packing tape", "ORD-1002 / Labels", "ORD-1003 / Cartons"];
    private int _requests;

    public MainView()
    {
        InitializeComponent();
        Search.PropertyChanged += (_, change) =>
        {
            if (change.Property == InputBox.TextProperty && string.IsNullOrWhiteSpace(Search.Text))
            {
                Result.Text = "No active results";
                Matches.Text = "Enter a keyword to search again.";
            }
        };
    }

    private void RunSearch(object? sender, SearchRequestedEventArgs e)
    {
        Requests.Text = $"Requests: {++_requests} / {e.Trigger}";
        var query = e.Query.Trim();
        var matches = query.Length == 0
            ? Array.Empty<string>()
            : Orders.Where(order => order.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
        Result.Text = $"Matches for '{query}': {matches.Length}";
        Matches.Text = matches.Length == 0 ? "No matching order" : string.Join(Environment.NewLine, matches);
    }
}
