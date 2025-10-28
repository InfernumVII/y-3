using Microsoft.EntityFrameworkCore;

public class ApplicationContext : DbContext
{
    public DbSet<MeteorologicalData> MeteorologicalData { get; set; }
 
    public ApplicationContext()
    {
        Database.Migrate();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Database=studs;Username=s468074;Password=*****");
    }
}