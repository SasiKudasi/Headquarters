using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Planing.Core.Categories;

namespace Planing.Infrastructure.Database.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c=>c.Id);
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(Category.CategoryMaxLength);
    }
}
