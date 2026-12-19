using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Planing.Core.Goals;

namespace Planing.Infrastructure.Database.Configurations;

internal sealed class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(Goal.GoalNameLength);

        builder.Property(g => g.Description)
            .IsRequired()
            .HasMaxLength(Goal.GoalDescriptionLength);

        builder.Property(g => g.CreatedAt)
            .IsRequired();

        builder.HasMany(entity => entity.Tags)
            .WithMany()
            .UsingEntity(
                "GoalTags",
                right => right.HasOne(typeof(Planing.Core.Tags.Tag)).WithMany().HasForeignKey("TagId"),
                left => left.HasOne(typeof(Goal)).WithMany().HasForeignKey("GoalId"),
                join => join.HasKey("GoalId", "TagId"));

        builder.Navigation(entity => entity.Tags)
            .HasField("_tags")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(g => g.Plans)
            .WithOne(p => p.Goal)
            .HasForeignKey(p => p.GoalId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Navigation(g => g.Plans)
            .HasField("_plans")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
