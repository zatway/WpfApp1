using System.ComponentModel.DataAnnotations.Schema;
using WpfApp1.Model.Enums;

namespace WpfApp1.Model;

public class Order : BaseEntity
{
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public DateTime DeliveryDate  { get; set; }
    
    public int PvzId { get; set; }
    [ForeignKey("PvzId")]
    public Pvz Pvz { get; set; }
    
    public int UserId { get; set; }
    [ForeignKey("UserId")]
    public User User { get; set; }
    
    public string CodeForGetting { get; set; } = String.Empty;
    public OrderStatus Status { get; set; }
    
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}