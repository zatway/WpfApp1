using System.ComponentModel.DataAnnotations.Schema;
using WpfApp1.Model.Enums;

namespace WpfApp1.Model;

public class User : BaseEntity
{
    public UserRole Role { get; set; }
    public string FullName { get; set; } = String.Empty;
    public string Login { get; set; } = String.Empty;
    public string HashPassword { get; set; } = String.Empty;
    public ICollection<Order>? Orders { get; set; }

}