namespace Planing.Application.Goals;

public interface IGoalReadRepository
{
    Task<GoalReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<GoalReadModel>> GetAllAsync(CancellationToken cancellationToken);
}
