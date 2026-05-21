using System.Windows;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class AddTovarWindow : Window
{
    public AddTovarWindow()
    {
        InitializeComponent();
        DataContext = new AddTovarViewModel();
    }
}