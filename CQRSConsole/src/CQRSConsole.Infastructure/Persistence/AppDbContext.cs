using CQRSConsole.Domain.Entities;
using CQRSConsole.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSConsole.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Domain.Entities.Console> Consoles { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ConsoleConfiguration());
    }
}