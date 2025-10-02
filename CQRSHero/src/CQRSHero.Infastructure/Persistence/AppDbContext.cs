using CQRSHero.Domain.Entities;
using CQRSHero.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSHero.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Hero> Heros { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new HeroConfiguration());
    }
}