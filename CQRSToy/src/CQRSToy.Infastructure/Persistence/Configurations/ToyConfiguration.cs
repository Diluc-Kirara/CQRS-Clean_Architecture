using CQRSToy.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSToy.Infastructure.Persistence.Configurations;

public class ToyConfiguration : IEntityTypeConfiguration<Toy>
{
    public void Configure(EntityTypeBuilder<Toy> builder)
    {
        builder.ToTable("Toys");

        builder.HasKey(x => x.Id);
        builder.HasKey(t => t.Name);
        builder.Property(t => t.Brand).HasMaxLength(50);
        builder.Property(t => t.Price).HasColumnType("decimal(18,2)");
        builder.Property(t => t.Material).HasMaxLength(50);
        builder.Property(t => t.Color).HasMaxLength(30);
    }
}