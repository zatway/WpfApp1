using WpfApp1.Model.Enums;

namespace WpfApp1.Model.Dictionary;

public static class OrderStatusDictionary
{
    public static Dictionary<string, OrderStatus> StringForOrderStatus { get; } = new()
    {
        {"Новый", OrderStatus.New},
        {"Завершен", OrderStatus.Success }
    }; 
    
    public static Dictionary<OrderStatus, string> OrderStatusForString { get; } = new()
    {
        {OrderStatus.New, "Новый"},
        { OrderStatus.Success, "Завершен" }
    };
}