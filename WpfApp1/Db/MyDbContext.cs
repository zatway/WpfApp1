using Microsoft.EntityFrameworkCore;
using WpfApp1.Model;

namespace WpfApp1.Db;

public class MyDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<Tovar> Tovars { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Pvz> Pvzs { get; set; }
    public DbSet<User> Users { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;DataBase=ekz;Username=postgres;Password=123");
        }
    }
}