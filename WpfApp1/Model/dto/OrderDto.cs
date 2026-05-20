namespace WpfApp1.Model.dto;

public class OrderDto
{
    public int OrderId { get; set; }
    public string Articul { get; set; }
    public string OrderStatus { get; set; }
    public string PvzAdress { get; set; }
    public string LocaleDateCreateOrder { get; set; }
    public string LocaleDateSuccessOrder { get; set; }
}