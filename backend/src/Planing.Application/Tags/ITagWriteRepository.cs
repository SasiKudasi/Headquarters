using Planing.Core.Tags;

namespace Planing.Application.Tags;

public interface ITagWriteRepository
{
    Task<Tag?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Tag>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task CreateAsync(Tag tag, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task DeleteAsync(Tag tag, CancellationToken cancellationToken);
}
