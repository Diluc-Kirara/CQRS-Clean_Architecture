using CQRSSeries.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSSeries.Infastructure.Persistence.Configurations;

public class SeriesConfiguration : IEntityTypeConfiguration<Series>
{
    public void Configure(EntityTypeBuilder<Series> builder)
    {
        builder.ToTable("Seriess");

        builder.HasKey(x => x.Id);
        builder.HasKey(s => s.Title);
        builder.Property(s => s.Genre).HasMaxLength(50);
        builder.Property(s => s.Director).HasMaxLength(100);
        builder.Property(s => s.Writer).HasMaxLength(100);
        builder.Property(s => s.Country).HasMaxLength(50);
    }
}