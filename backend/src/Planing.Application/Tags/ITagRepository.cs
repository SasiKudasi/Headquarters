using Planing.Core.Tags;

namespace Planing.Application.Tags
{
    public interface ITagRepository
    {
        Task<Tag?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken cancellationToken);
        Task CreateAsync(Tag tag, CancellationToken cancellationToken);
        Task UpdateAsync(Tag tag, CancellationToken cancellationToken);
        Task DeleteAsync(Tag tag, CancellationToken cancellationToken);
    }
}
