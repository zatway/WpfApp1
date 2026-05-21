using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Db;
using WpfApp1.Model;
using WpfApp1.Model.Dictionary;
using WpfApp1.Model.dto;
using WpfApp1.Model.Enums;
using WpfApp1.Service;
using WpfApp1.View;

namespace WpfApp1.ViewModel;

public partial class AdminViewModel : ObservableObject
{
    [ObservableProperty] private string _fullName;
    
    [ObservableProperty] private ObservableCollection<TovarDto> _tovarList = new ObservableCollection<TovarDto>();
    [ObservableProperty] private TovarDto _selectedTovar;    
    [ObservableProperty] private bool _isNullTovarList = false;    
    [ObservableProperty] private bool _isSelectedTovar = false;    

    [ObservableProperty] private string _textSearch;
    
    [ObservableProperty] private string _selectedSortScladCount = "Все поставщики";
    [ObservableProperty] private ObservableCollection<string> _sortScladCountItems = new ()
    {
        "По возрастанию",
        "По убыванию"
    }; 
    
    [ObservableProperty] private string _selectedSortPostavshik;
    [ObservableProperty] private ObservableCollection<string> _sortPostavshikItems = new ();
    
    private List<TovarDto> _allTovars = new();
    private UserRole _role = new();
    public AdminViewModel(User user)
    {
        _role = user.Role;
        FullName = user.FullName;
        LoadPostavshikList();
        LoadTovarList();
    }
    
    
    partial void OnTextSearchChanged(string value)
    {
        SetProperty(ref _textSearch, value);
        SearchAndSortData();
    }

    partial void OnSelectedSortScladCountChanged(string value)
    {
        SetProperty(ref _selectedSortScladCount, value);
        SearchAndSortData();
    }
    
    partial void OnSelectedSortPostavshikChanged(string value)
    {
        SetProperty(ref _selectedSortPostavshik, value);
        SearchAndSortData();
    }

    partial void OnSelectedTovarChanged(TovarDto? value)
    {
        IsSelectedTovar = value != null;
    }
    
    private void SearchAndSortData()
    {
        IEnumerable<TovarDto> filtered = _allTovars;
        
        if (!String.IsNullOrEmpty(_textSearch))
        {
            string search = _textSearch.ToLower().Trim();
            filtered = _allTovars.Where(x => 
                x.Category.Trim().Contains(search) 
                || x.Name.Trim().Contains(search) 
                || x.Description.Trim().Contains(search) 
                || x.Manufacturer.Trim().Contains(search) 
                || x.Postavshik.Trim().Contains(search) 
                || x.UnitMeasure.Trim().Contains(search));
        }
        filtered = SelectedSortScladCount switch
        {
            "По возрастанию" => filtered.OrderBy(x => x.CountWithSclad),
            "По убыванию" => filtered.OrderByDescending(x => x.CountWithSclad),
            _ => filtered
        };

        filtered = SelectedSortPostavshik switch
        {
            "Все поставщики" => filtered,
            null => filtered,
            _ => filtered.Where(x => x.Postavshik.Trim().ToLower() == SelectedSortPostavshik.Trim().ToLower())
        };
        
        TovarList = new ObservableCollection<TovarDto>(filtered);
        IsNullTovarList = filtered?.Count() <= 0;
    }

    private void LoadPostavshikList()
    {
        var context = new MyDbContext();
        SortPostavshikItems = new ObservableCollection<string>();
        SortPostavshikItems.Add("Все поставщики");
        context.Tovars.Select(x => x.Postavshik).Distinct().ToList().ForEach(x => SortPostavshikItems.Add(x));
    }
    
    private void LoadTovarList()
    {
        var context = new MyDbContext();
        _allTovars = (context.Tovars.AsNoTracking().AsEnumerable().Select(t =>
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
        SearchAndSortData();
    }

    [RelayCommand]
    private void Orders()
    {
        var existing = Application.Current.Windows
            .OfType<OrdersWindow>()
            .FirstOrDefault();
        
        if (existing != null)
        {
            existing.Activate();
            if (existing.WindowState == WindowState.Minimized)
                existing.WindowState = WindowState.Normal;
            return;
        }
        
        Window window = new OrdersWindow(_role);
        window.ShowDialog();
    }
    
    [RelayCommand]
    private void AddTovar()
    {
        var existing = Application.Current.Windows.OfType<AddTovarWindow>().FirstOrDefault();
        if (existing != null)
        {
            existing.Activate();
            existing.WindowState = WindowState.Normal;
            return;
        }

        var addWindow = new AddTovarWindow();
        addWindow.ShowDialog();
        LoadTovarList();
    }
    
    public void EditTovar()
    {
        if (SelectedTovar == null) return;

        var existing = Application.Current.Windows.OfType<EditTovarWindow>().FirstOrDefault();

        if (existing != null)
        {
            existing.Activate();
            existing.WindowState = WindowState.Normal;
            return;
        }
        
        Window editWindow = new EditTovarWindow(SelectedTovar);
        editWindow.ShowDialog();
        LoadTovarList();
    }
    
    [RelayCommand]
    private void DeleteTovar()
    {
        if (SelectedTovar == null)
        {
            MessageBox.Show("Ошибка удаления", "Не удалось удалить товар", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        var result = MessageBox.Show("Уверены что хотите удалить товар?", "Товар будет удален безвозвратно", 
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if(result == MessageBoxResult.No) return;
        var context = new MyDbContext();
        var findTovar = context.Tovars.FirstOrDefault(t => t.Id == SelectedTovar.Id);
        if(findTovar == null)
        {
            MessageBox.Show("Ошибка удаления", "Не удалось удалить товар", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        context.Tovars.Remove(findTovar);
        context.SaveChanges();
        SelectedTovar = null;
        LoadTovarList();
        ImageHelper.DeleteImageForPath(findTovar.PhotoPath);
    }
    
    [RelayCommand]
    private void Logout()
    {
        Window window = new LoginView();
        window.Show();
        Application.Current.Windows[0].Close();
    }
}