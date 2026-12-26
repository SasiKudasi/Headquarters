using Contracts.Responses;

namespace Planing.Application.Tags;

public interface ITagReadRepository
{
    Task<TagResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<TagResponse>> GetAllAsync(CancellationToken cancellationToken);
}
