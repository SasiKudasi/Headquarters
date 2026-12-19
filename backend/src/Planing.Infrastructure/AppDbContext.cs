using Microsoft.EntityFrameworkCore;
using Planing.Core.Tags;
using Planing.Core.Goals;
using Planing.Core.Plans;
using Planing.Infrastructure.Database.Configurations;

namespace Planing.Infrastructure.Database;

public class AppDbContext : DbContext
{

    public DbSet<Tag> Tags { get; init; }
    public DbSet<Goal> Goals { get; init; }
    public DbSet<Plan> Plans { get; init; }
    public DbSet<PlanItem> PlanItems { get; init; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TagConfiguration());
        modelBuilder.ApplyConfiguration(new GoalConfiguration());
        modelBuilder.ApplyConfiguration(new PlanConfiguration());
        modelBuilder.ApplyConfiguration(new PlanItemConfiguration());
    }
}
