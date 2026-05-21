using System.Windows;
using System.Windows.Input;
using WpfApp1.Model;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class AdminWindow : Window
{
    private AdminViewModel _viewModel;
    public AdminWindow(User user)
    {
        InitializeComponent();
        _viewModel = new AdminViewModel(user);
        DataContext = _viewModel;
    }

    private void Control_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        _viewModel.EditTovar();
    }
}