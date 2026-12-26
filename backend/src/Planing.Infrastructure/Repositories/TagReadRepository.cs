using Contracts.Responses;
using Microsoft.EntityFrameworkCore;
using Planing.Application.Tags;

namespace Planing.Infrastructure.Database.Repositories;

public sealed class TagReadRepository(AppDbContext dbContext) : ITagReadRepository
{
    private IQueryable<TagResponse> Query(Guid? id = null) =>
        dbContext.Tags
            .AsNoTracking()
            .Where(entity => id == null || entity.Id == id)
            .Select(tag => new TagResponse(tag.Id, tag.Name));

    public Task<TagResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Query(id).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<TagResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        await Query().ToListAsync(cancellationToken);
}
