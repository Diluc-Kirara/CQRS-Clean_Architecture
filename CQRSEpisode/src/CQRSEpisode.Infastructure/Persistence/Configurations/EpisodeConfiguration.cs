using CQRSEpisode.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSEpisode.Infastructure.Persistence.Configurations;

public class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
{
    public void Configure(EntityTypeBuilder<Episode> builder)
    {
        builder.ToTable("Episodes");

        builder.HasKey(x => x.Id);
        builder.HasKey(e => new { e.Season, e.Number });
        builder.Property(e => e.Title).HasMaxLength(200);
        builder.Property(e => e.Director).HasMaxLength(100);
        builder.Property(e => e.Writer).HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(1000);
    }
}