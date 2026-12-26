

using Application.Shared.Abstractions;
using Contracts.Responses;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Tags.Queries.GetAll
{
    public sealed class GetTagsQueryHandler(ITagReadRepository repo) : IQueryHandler<IReadOnlyList<TagResponse>, GetTagsQuery>
    {
        public async Task<Result<IReadOnlyList<TagResponse>>> HandleAsync(GetTagsQuery command, CancellationToken cancellationToken = default)
        {
            var tags = await repo.GetAllAsync(cancellationToken);
            return Result<IReadOnlyList<TagResponse>>.Success(tags);
        }
    }
}
