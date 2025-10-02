using CQRSConsole.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSConsole.Infastructure.Persistence.Configurations;

public class ConsoleConfiguration : IEntityTypeConfiguration<Domain.Entities.Console>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Console> builder)
    {
        builder.ToTable("Consoles");

        builder.HasKey(x => x.Id);
        builder.HasKey(c => c.Model);
        builder.Property(c => c.Brand).HasMaxLength(50);
        builder.Property(c => c.Price).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Color).HasMaxLength(30);
        builder.Property(c => c.Storage).HasMaxLength(50);
    }
}