using CQRSToy.Domain.Entities;
using CQRSToy.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSToy.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Toy> Toys { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ToyConfiguration());
    }
}