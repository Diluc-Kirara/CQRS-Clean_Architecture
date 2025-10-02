using CQRSStory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRSStory.Infastructure.Persistence.Configurations;

public class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> builder)
    {
        builder.ToTable("Storys");

        builder.HasKey(x => x.Id);
        builder.HasKey(s => s.Title);
        builder.Property(s => s.Author).HasMaxLength(100);
        builder.Property(s => s.Genre).HasMaxLength(50);
        builder.Property(s => s.Summary).HasMaxLength(1000);
    }
}