using Microsoft.EntityFrameworkCore;

namespace Lab7_8.Persistence.Data;

public class AppDbContext : DbContext
{
    public DbSet<CarBrand> CarBrands { get; set; }
    public DbSet<CarModel> CarModels { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Database.EnsureCreated();
    }
}