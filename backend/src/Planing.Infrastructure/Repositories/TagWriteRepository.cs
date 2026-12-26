using Microsoft.EntityFrameworkCore;
using Planing.Application.Tags;
using Planing.Core.Tags;

namespace Planing.Infrastructure.Database.Repositories;

public sealed class TagWriteRepository(AppDbContext dbContext) : ITagWriteRepository
{
    public Task<Tag?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Tags
            .FirstOrDefaultAsync(tag => tag.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Tag>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await dbContext.Tags.Where(tag => ids.Contains(tag.Id)).ToListAsync(cancellationToken);

    public async Task CreateAsync(Tag tag, CancellationToken cancellationToken)
    {
        dbContext.Tags.Add(tag);
        await SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync(Tag tag, CancellationToken cancellationToken)
    {
        dbContext.Tags.Remove(tag);
        await SaveChangesAsync(cancellationToken);
    }
}
