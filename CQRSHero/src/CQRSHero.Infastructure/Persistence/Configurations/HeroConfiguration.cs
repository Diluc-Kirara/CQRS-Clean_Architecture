using CQRSHero.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSHero.Infastructure.Persistence.Configurations;

public class HeroConfiguration : IEntityTypeConfiguration<Hero>
{
    public void Configure(EntityTypeBuilder<Hero> builder)
    {
        builder.ToTable("Heros");

        builder.HasKey(x => x.Id);
        builder.HasKey(h => h.Name);
        builder.Property(h => h.Alias).HasMaxLength(50);
        builder.Property(h => h.Team).HasMaxLength(50);
        builder.Property(h => h.Weapon).HasMaxLength(50);
    }
}