using Microsoft.EntityFrameworkCore;
using Planing.Application.Goals;
using Planing.Core.Goals;

namespace Planing.Infrastructure.Database.Repositories;

public sealed class GoalWriteRepository(AppDbContext dbContext) : IGoalWriteRepository
{
    public Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Goals
            .AsSplitQuery()
            .Include(goal => goal.Tags)
            .Include(goal => goal.Plans)
            .FirstOrDefaultAsync(goal => goal.Id == id, cancellationToken);

    public async Task CreateAsync(Goal goal, CancellationToken cancellationToken)
    {
        dbContext.Goals.Add(goal);
        await SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync(Goal goal, CancellationToken cancellationToken)
    {
        dbContext.Goals.Remove(goal);
        await SaveChangesAsync(cancellationToken);
    }
}
