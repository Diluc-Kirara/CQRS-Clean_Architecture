using CQRSCharacter.Domain.Entities;
using CQRSCharacter.Infastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRSCharacter.Infastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Character> Characters { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new CharacterConfiguration());
    }
}