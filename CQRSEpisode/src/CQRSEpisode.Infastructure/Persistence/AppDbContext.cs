using CQRSEpisode.Domain.Entities;
using CQRSEpisode.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSEpisode.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Episode> Episodes { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new EpisodeConfiguration());
    }
}