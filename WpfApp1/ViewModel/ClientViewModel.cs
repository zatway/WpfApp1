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
        _fullName = user.FullName;
        LoadTovarList();
    }
    
    private void LoadTovarList()
    {
        var context = new MyDbContext();
        TovarList = new ObservableCollection<TovarDto>(context.Tovars.AsEnumerable().Select(t =>
        {
            var hasSale = t.ActualSale != null && t.ActualSale > 0;
    
            var salePrice = hasSale 
                ? t.Price - (t.Price * (t.ActualSale ?? 0) / 100) 
                : t.Price;
            
            var image = ImageHelper.Load(t.PhotoPath == null
                ? Path.Combine(AppContext.BaseDirectory, "ImportFiles", "picture.png")
                : t.PhotoPath);
            
            return new TovarDto()
            {
                Id = t.Id,
                BackColor = t.CountWithSclad < 0 ? "#ADD8E6" : t.ActualSale > 15 ? "#2E8B57" : "#FFFFFF",
                ImgSource = image,
                Category = TovarCategoryDictionary.TovarTypeForString[t.Category],
                Name = t.Name,
                Description = t.Description,
                Manufacturer = t.Manufacturer,
                Postavshik = t.Postavshik,
                CountWithSclad = t.CountWithSclad.ToString(),
                IsHaveSclad = t.CountWithSclad > 0,
                Price = t.Price.ToString(),
                SalePrice = hasSale ? Math.Round(salePrice, 2).ToString() : null,
                IsHaveSale = hasSale,
                IsDontHaveSale = !hasSale,
                UnitMeasure = t.UnitMeasure,
                Sale = t.ActualSale.ToString() ?? "0"
            };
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