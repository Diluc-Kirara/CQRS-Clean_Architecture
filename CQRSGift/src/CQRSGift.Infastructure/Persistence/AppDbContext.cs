using CQRSGift.Domain.Entities;
using CQRSGift.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSGift.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Gift> Gifts { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new GiftConfiguration());
    }
}