using System.Windows;
using WpfApp1.Model;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class ManagerWindow : Window
{
    public ManagerWindow(User user)
    {
        InitializeComponent();
        DataContext = new ManagerViewModel(user);
    }
}