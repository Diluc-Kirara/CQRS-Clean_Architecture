using CQRSGame.Domain.Entities;
using CQRSGame.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSGame.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Game> Games { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new GameConfiguration());
    }
}