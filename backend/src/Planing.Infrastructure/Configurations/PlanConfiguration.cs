using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Planing.Core.Plans;

namespace Planing.Infrastructure.Database.Configurations;

internal sealed class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Plan.PlanNameLength);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(Plan.PlanDescriptionLength);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.HasMany(entity => entity.Tags)
            .WithMany()
            .UsingEntity(
                "PlanTags",
                right => right.HasOne(typeof(Planing.Core.Tags.Tag)).WithMany().HasForeignKey("TagId"),
                left => left.HasOne(typeof(Plan)).WithMany().HasForeignKey("PlanId"),
                join => join.HasKey("PlanId", "TagId"));

        builder.Navigation(entity => entity.Tags)
            .HasField("_tags")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(p => p.Items)
            .WithOne(i => i.Plan)
            .HasForeignKey(i => i.PlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
