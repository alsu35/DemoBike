using Microsoft.EntityFrameworkCore;
using BikeApp;

namespace dbApp;

public class AppDbContext : DbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<PickupPoint> PickupPoints => Set<PickupPoint>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseNpgsql(
        "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=123;SearchPath=bike"
    );
}