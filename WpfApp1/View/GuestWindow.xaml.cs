using System.Windows;
using WpfApp1.Model;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class GuestWindow : Window
{
    public GuestWindow()
    {
        InitializeComponent();
        DataContext = new GuestViewModel();
    }
}