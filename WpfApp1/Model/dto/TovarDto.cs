using System.Windows.Media.Imaging;

namespace WpfApp1.Model.dto;

public class TovarDto
{
    public int Id { get; set; }
    public string BackColor { get; set; }
    public BitmapImage ImgSource { get; set; }
    public string Category { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Manufacturer { get; set; }
    public string Postavshik { get; set; }
    public string Price { get; set; }
    public string? SalePrice {get;set;}
    public bool IsHaveSale {get;set;}
    public bool IsDontHaveSale {get;set;}
    public string UnitMeasure { get; set; }
    public string CountWithSclad { get; set; }
    public bool IsHaveSclad { get; set; }
    public string Sale { get; set; }
}