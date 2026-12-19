

using Application.Shared.Abstractions;
using Contracts.Responses;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Tags.Queries.GetAll
{
    public sealed class GetTagsQueryHandler(ITagRepository repo) : IQueryHandler<IReadOnlyList<TagResponse>, GetTagsQuery>
    {
        public async Task<Result<IReadOnlyList<TagResponse>>> HandleAsync(GetTagsQuery command, CancellationToken cancellationToken = default)
        {
            var tags = await repo.GetAllAsync(cancellationToken);
            var tagResponses = tags.Select(c => new TagResponse(c.Id, c.Name)).ToList();
            return Result<IReadOnlyList<TagResponse>>.Success(tagResponses);
        }
    }
}
