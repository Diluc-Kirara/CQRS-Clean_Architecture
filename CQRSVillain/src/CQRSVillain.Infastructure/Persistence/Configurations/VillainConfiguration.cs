using CQRSVillain.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSVillain.Infastructure.Persistence.Configurations;

public class VillainConfiguration : IEntityTypeConfiguration<Villain>
{
    public void Configure(EntityTypeBuilder<Villain> builder)
    {
        builder.ToTable("Villains");

        builder.HasKey(x => x.Id);
        builder.HasKey(v => v.Name);
        builder.Property(v => v.Alias).HasMaxLength(50);
        builder.Property(v => v.Team).HasMaxLength(50);
        builder.Property(v => v.Weapon).HasMaxLength(50);
    }
}