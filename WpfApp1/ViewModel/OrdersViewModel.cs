using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Db;
using WpfApp1.Model.Dictionary;
using WpfApp1.Model.dto;
using WpfApp1.Model.Enums;
using WpfApp1.View;

namespace WpfApp1.ViewModel;

public partial class OrdersViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<OrderDto> _orders;
    [ObservableProperty] private bool _isAdmin;
    
    private readonly UserRole _role;
    
    public OrdersViewModel(UserRole role)
    {
        _role = role;        
        IsAdmin = role == UserRole.Admin;
        LoadOrders();
    }

    private void LoadOrders()
    {
        var context = new MyDbContext();
        Orders = new ObservableCollection<OrderDto>(context.Orders.Include(o => o.Items).Include(o => o.Pvz)
            .Select(o =>
                new OrderDto()
                {
                    OrderId = o.Id,
                    Articul = String.Join(',', o.Items.Select(i => $"{i.Tovar.Articul ?? i.TovarId.ToString()}, {i.Count}").ToArray()),
                    OrderStatus = OrderStatusDictionary.OrderStatusForString[o.Status],
                    PvzAdress = o.Pvz.Adress,
                    LocaleDateCreateOrder = o.Date.ToString("dd.MM.yyyy"),
                    LocaleDateSuccessOrder = o.DeliveryDate.ToString("dd.MM.yyyy"),
                }
            ).ToList());
    }

    [RelayCommand]
    private void Back()
    {
        Application.Current.Windows
            .OfType<OrdersWindow>()
            .FirstOrDefault()?.Close();
    }
}