using CQRSCharacter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSCharacter.Infastructure.Persistence.Configurations;

public class CharacterConfiguration : IEntityTypeConfiguration<Character>
{
    public void Configure(EntityTypeBuilder<Character> builder)
    {
        builder.ToTable("Characters");

        builder.HasKey(x => x.Id);
        builder.HasKey(c => c.Name);
        builder.Property(c => c.Role).HasMaxLength(50);
        builder.Property(c => c.Weapon).HasMaxLength(50);
    }
}