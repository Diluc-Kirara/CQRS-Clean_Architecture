using CQRSGift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSGift.Infastructure.Persistence.Configurations;
public class GiftConfiguration : IEntityTypeConfiguration<Gift>
{
    public void Configure(EntityTypeBuilder<Gift> builder)
    {
        builder.ToTable("Gifts");

        builder.HasKey(g => g.GiftId);
        builder.Property(g => g.Name).IsRequired().HasMaxLength(100);
        builder.Property(g => g.Price).HasColumnType("decimal(18,2)");
        builder.Property(g => g.Type).HasMaxLength(50);
        builder.Property(g => g.Occasion).HasMaxLength(100);
        builder.Property(g => g.Sender).HasMaxLength(100);
        builder.Property(g => g.Receiver).HasMaxLength(100);
        builder.Property(g => g.Notes).HasMaxLength(500);
        builder.Property(g => g.Store).HasMaxLength(100);
    }
}