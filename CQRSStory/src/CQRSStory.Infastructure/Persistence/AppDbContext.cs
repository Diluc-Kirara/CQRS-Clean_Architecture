using CQRSStory.Domain.Entities;
using CQRSStory.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSStory.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Story> Storys { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new StoryConfiguration());
    }
}