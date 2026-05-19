using System.Windows;
using WpfApp1.Model;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class ClientWindow : Window
{
    public ClientWindow(User user)
    {
        InitializeComponent();
        DataContext = new ClientViewModel(user);
    }
}