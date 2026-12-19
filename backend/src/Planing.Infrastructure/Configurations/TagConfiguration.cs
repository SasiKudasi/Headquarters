using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Planing.Core.Tags;

namespace Planing.Infrastructure.Database.Configurations;

internal sealed class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.HasKey(c=>c.Id);
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(Tag.TagMaxLength);
    }
}
