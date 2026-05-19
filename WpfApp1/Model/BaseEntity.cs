using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp1.Model;

public abstract class BaseEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
}