using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Db;
using WpfApp1.Model;
using WpfApp1.Model.Dictionary;
using WpfApp1.Model.dto;
using WpfApp1.Service;
using WpfApp1.View;

namespace WpfApp1.ViewModel;

public partial class ClientViewModel : ObservableObject
{
    [ObservableProperty] private string _fullName;
    [ObservableProperty] private ObservableCollection<TovarDto> _tovarList = new ObservableCollection<TovarDto>();
    public ClientViewModel(User user)
    {
        var context = new MyDbContext();
        _fullName = user.FullName;
        TovarList = new ObservableCollection<TovarDto>(context.Tovars.AsEnumerable().Select(t => new TovarDto()
        { 
            BackColor = t.ActualSale > 15 ? "#2E8B57" : "White",
                ImgSource = t.PhotoPath == null
                    ? Path.Combine(AppContext.BaseDirectory, "ImportFIles", "picture.png")
                    : t.PhotoPath,
                Category = TovarCategoryDictionary.TovarTypeForString[t.Category],
                Name = t.Name,
                Description = t.Description,
                Manufacturer = t.Manufacturer,
                Postavshik = t.Postavshik,
                CountWithSclad = t.CountWithSclad.ToString(),
                Price = t.Price,
                UnitMeasure = t.UnitMeasure,
                Sale = t.ActualSale.ToString()
        }).ToList());
    }

    [RelayCommand]
    private void Logout()
    {
        Window window = new LoginView();
        window.Show();
        Application.Current.Windows[0].Close();
    }
}