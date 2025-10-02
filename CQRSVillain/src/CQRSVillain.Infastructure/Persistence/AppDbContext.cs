using CQRSVillain.Domain.Entities;
using CQRSVillain.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSVillain.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Villain> Villains { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new VillainConfiguration());
    }
}