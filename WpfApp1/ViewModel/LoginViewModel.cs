using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Db;
using WpfApp1.Model;
using WpfApp1.Model.Enums;
using WpfApp1.View;

namespace WpfApp1.ViewModel;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty] private string _login;
    [ObservableProperty] private string _password;

    [RelayCommand]
    private void Auth()
    {
        var context = new MyDbContext();
        var user = context.Users.FirstOrDefault(x => x.Login == Login);
        if (user == null || !BCrypt.Net.BCrypt.Verify(Password, user.HashPassword))
        {
            MessageBox.Show("Неверный логин или пароль");
            return;
        }

        Window window = user.Role switch
        {
            UserRole.Admin => new AdminWindow(user),
            UserRole.Manager      => new ManagerWindow(user),
            _      => new ClientWindow(user),
        };
        window.Show();
        Application.Current.Windows[0].Close();
    }

    [RelayCommand]
    private void ContinueAsGuest()
    {
        new GuestWindow().Show();
        Application.Current.Windows[0].Close();
    }
}