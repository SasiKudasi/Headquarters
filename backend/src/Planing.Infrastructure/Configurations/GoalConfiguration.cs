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

        builder.HasOne(g => g.Category)
            .WithMany()
            .HasForeignKey(g => g.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(g => g.Plans)
            .WithOne(p => p.Goal)
            .HasForeignKey(p => p.GoalId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Navigation(g => g.Plans)
            .HasField("_plans")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
