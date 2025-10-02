using CQRSGame.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSGame.Infastructure.Persistence.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");

        builder.HasKey(x => x.Id);
        builder.HasKey(g => g.Title);
        builder.Property(g => g.Genre).HasMaxLength(50);
        builder.Property(g => g.Platform).HasMaxLength(50);
        builder.Property(g => g.Price).HasColumnType("decimal(18,2)");
        builder.Property(g => g.Rating).HasColumnType("decimal(3,1)");
    }
}