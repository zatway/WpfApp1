using System.Windows;
using WpfApp1.Model.dto;
using WpfApp1.ViewModel;

namespace WpfApp1.View;

public partial class EditTovarWindow : Window
{
    public EditTovarWindow(TovarDto tovar)
    {
        InitializeComponent();
        DataContext = new EditTovarViewModel(tovar);
    }
}