using System.Windows;
using WpfApp1.Model.Enums;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class OrdersWindow : Window
{
    public OrdersWindow(UserRole role)
    {
        InitializeComponent();
        DataContext = new OrdersViewModel(role);
    }
}