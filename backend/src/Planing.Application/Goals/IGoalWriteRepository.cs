using Planing.Core.Goals;

namespace Planing.Application.Goals;

public interface IGoalWriteRepository
{
    Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task CreateAsync(Goal goal, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task DeleteAsync(Goal goal, CancellationToken cancellationToken);
}
