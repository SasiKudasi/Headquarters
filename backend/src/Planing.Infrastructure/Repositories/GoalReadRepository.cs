using Contracts.Responses;
using Microsoft.EntityFrameworkCore;
using Planing.Application.Goals;

namespace Planing.Infrastructure.Database.Repositories;

public sealed class GoalReadRepository(AppDbContext dbContext) : IGoalReadRepository
{
    private IQueryable<GoalReadModel> Query(Guid? id = null) =>
        dbContext.Goals
            .AsNoTracking()
            .Where(entity => id == null || entity.Id == id)
            .AsSplitQuery()
            .Select(goal => new GoalReadModel(
                goal.Id,
                goal.Name,
                goal.Description,
                goal.CreatedAt,
                goal.Deadline,
                goal.Status,
                goal.Tags.Select(tag => new TagResponse(tag.Id, tag.Name)).ToList(),
                goal.Plans.Select(plan => new GoalPlanSummary(plan.Id, plan.Name, plan.Status)).ToList()));

    public Task<GoalReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Query(id).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<GoalReadModel>> GetAllAsync(CancellationToken cancellationToken) =>
        await Query().ToListAsync(cancellationToken);
}
