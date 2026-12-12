using System;
using System.ComponentModel;

namespace OrderWorkbench.Models;

public sealed class Order : INotifyPropertyChanged
{
    private string _name;

    public Order(string orderNumber, string name, DateOnly orderDate)
    {
        OrderNumber = orderNumber;
        _name = name;
        OrderDate = orderDate;
    }

    public string OrderNumber { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (_name == value)
            {
                return;
            }

            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    public DateOnly OrderDate { get; }

    public event PropertyChangedEventHandler? PropertyChanged;
}
