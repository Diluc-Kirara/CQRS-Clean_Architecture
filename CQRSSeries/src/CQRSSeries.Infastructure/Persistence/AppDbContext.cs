using CQRSSeries.Domain.Entities;
using CQRSSeries.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSSeries.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Series> Seriess { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new SeriesConfiguration());
    }
}