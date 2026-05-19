using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp1.Model;

public class OrderItem : BaseEntity
{
    public int TovarId { get; set; }
    [ForeignKey("TovarId")]
    public Tovar Tovar { get; set; }   
    public int OrderId { get; set; }
    [ForeignKey("OrderId")]
    public Order Order { get; set; }
    public int Count { get; set; }
}