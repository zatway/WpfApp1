using System.Windows;
using WpfApp1.Model;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class AdminWindow : Window
{
    public AdminWindow(User user)
    {
        InitializeComponent();
        DataContext = new AdminViewModel(user);
    }
}