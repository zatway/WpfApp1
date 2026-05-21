using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using WpfApp1.Db;
using WpfApp1.Model;
using WpfApp1.Model.Dictionary;
using WpfApp1.Model.dto;
using WpfApp1.Service;
using WpfApp1.View;

namespace WpfApp1.ViewModel;

public partial class EditTovarViewModel : ObservableObject
{
    [ObservableProperty] private BitmapImage _image;
    [ObservableProperty] private bool _hasImage;

    [ObservableProperty] private string _category;
    [ObservableProperty] private ObservableCollection<string> _categoryList;

    [ObservableProperty] private string _name;
    [ObservableProperty] private string _description;
    [ObservableProperty] private string _manufacturer;
    [ObservableProperty] private string _postavshik;
    [ObservableProperty] private string _price;
    [ObservableProperty] private string _unitMeasure;
    [ObservableProperty] private string _countWithSclad;
    [ObservableProperty] private string _sale;

    private Tovar _tovar;
    private bool _isChangedImage = false;
    private readonly MyDbContext _context;

    public EditTovarViewModel(TovarDto tovarDto)
    {
        _categoryList = new ObservableCollection<string>(TovarCategoryDictionary.StringForTovarType.Keys);

        Image = tovarDto.ImgSource;
        Category = tovarDto.Category;
        Name = tovarDto.Name;
        Description = tovarDto.Description;
        Manufacturer = tovarDto.Manufacturer;
        Postavshik = tovarDto.Postavshik;
        Price = tovarDto.Price;
        UnitMeasure = tovarDto.UnitMeasure;
        CountWithSclad = tovarDto.CountWithSclad;
        Sale = tovarDto.Sale;

        _context = new MyDbContext();
        _tovar = _context.Tovars.FirstOrDefault(t => t.Id == tovarDto.Id);
        HasImage = _tovar?.PhotoPath != null;
    }

    [RelayCommand]
    private void ChangeImage()
    {
        var fileDialog = new OpenFileDialog()
        {
            Title = "Выберите картинку",
            Filter = "Картинки |*.jpg;*.png"
        };
        fileDialog.ShowDialog();
        if (fileDialog.FileName == null) return;
        
        var newImage = ImageHelper.Load(fileDialog.FileName);
        if (newImage.Width > 200 || newImage.Height > 300)
        {
            MessageBox.Show("Изображение должно быть не более 300Х200");
            return;
        }
        Image = newImage;
        if(_tovar.PhotoPath != null)
            File.Delete(_tovar.PhotoPath);
        _tovar.PhotoPath = fileDialog.FileName;
        _context.SaveChanges();
        HasImage = true;
    }

    [RelayCommand]
    private void DeleteImage()
    {
        Image = ImageHelper.Load(Path.Combine(AppContext.BaseDirectory, "ImportsFiles", "picture.png"));
        _tovar.PhotoPath = null;
        HasImage = false;
    }

    [RelayCommand]
    private void SaveTovar()
    {
        if (String.IsNullOrEmpty(Name) || String.IsNullOrEmpty(Category) || String.IsNullOrEmpty(Description) ||
            String.IsNullOrEmpty(Manufacturer)
            || String.IsNullOrEmpty(Postavshik) || String.IsNullOrEmpty(Price) || String.IsNullOrEmpty(UnitMeasure) ||
            String.IsNullOrEmpty(CountWithSclad))
        {
            MessageBox.Show("Заполните все поля");
            return;
        }

        var priceText = Price.Replace(',', '.');
        if (!double.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        {
            MessageBox.Show("В поле \"Цена\" указано не число");
            return;
        }

        if (price <= 0 || price != Math.Round(price, 2))
        {
            MessageBox.Show("Цена не может быть меньше или равна 0 и может содержать 2 символа после запятой");
            return;
        }
        if (!int.TryParse(CountWithSclad, NumberStyles.Number, CultureInfo.InvariantCulture,
                out var countWithSclad))
        {
            MessageBox.Show("В поле \"Количество на складе\" указано не целое число");
            return;
        }
        
        if (countWithSclad <= 0)
        {
            MessageBox.Show("Цена не может быть меньше или равна 0");
            return;
        }

        if (!int.TryParse(Sale, NumberStyles.Number, CultureInfo.InvariantCulture,
                out var sale))
        {
            MessageBox.Show("В поле \"Скидка\" указано не целое число");
            return;
        }
        
        if (countWithSclad <= 0)
        {
            MessageBox.Show("Скидка не может быть меньше или равна 0");
            return;
        }
       
        _tovar.Postavshik = Postavshik;
        _tovar.Description = Description;
        _tovar.Name = Name;
        _tovar.Manufacturer = Manufacturer;
        _tovar.Postavshik = Postavshik;
        _tovar.Price = price;
        _tovar.UnitMeasure = UnitMeasure;
        _tovar.CountWithSclad = countWithSclad;
        _tovar.ActualSale = sale;
        _tovar.Category = TovarCategoryDictionary.StringForTovarType[Category];
        _context.SaveChanges();

      
        Application.Current.Windows.OfType<AdminWindow>().FirstOrDefault()?.Activate();
        Application.Current.Windows.OfType<EditTovarWindow>().FirstOrDefault()?.Close();
    }

    [RelayCommand]
    private void GoBack()
    {
        Application.Current.Windows.OfType<AdminWindow>().FirstOrDefault()?.Activate();
        Application.Current.Windows.OfType<EditTovarWindow>().FirstOrDefault()?.Close();
    }
}