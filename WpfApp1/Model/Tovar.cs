using WpfApp1.Model.Enums;

namespace WpfApp1.Model;

public class Tovar : BaseEntity
{
    public string Articul { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
    public string UnitMeasure { get; set; } = String.Empty;
    public string Price { get; set; } = String.Empty;
    public string Postavshik { get; set; } = String.Empty;
    public string Manufacturer { get; set; } = String.Empty;
    public Category Category { get; set; }
    public int ActualSale { get; set; }
    public int CountWithSclad { get; set; }
    public string Description { get; set; } = String.Empty;
    public string? PhotoPath { get; set; } = String.Empty;
}