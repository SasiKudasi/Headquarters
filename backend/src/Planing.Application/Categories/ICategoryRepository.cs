using Planing.Core.Categories;

namespace Planing.Application.Categories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken);
        Task CreateAsync(Category category, CancellationToken cancellationToken);
        Task UpdateAsync(Category category, CancellationToken cancellationToken);
        Task<bool> TryDeleteAsync(Category category, CancellationToken cancellationToken);
    }
}
