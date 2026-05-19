namespace WpfApp1.Model;

public class Pvz : BaseEntity
{
    public string Adress { get; set; }
    
    public ICollection<Order> Orders { get; set; }
}