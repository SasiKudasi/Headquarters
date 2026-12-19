using Application.Shared.Abstractions;
using Contracts.Responses;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Tags.Queries.GetById;

public sealed class GetTagByIdQueryHandler(ITagRepository repo) : IQueryHandler<TagResponse, GetTagByIdQuery>
{
    public async Task<Result<TagResponse>> HandleAsync(GetTagByIdQuery command, CancellationToken cancellationToken = default)
    {
        var tag = await repo.GetByIdAsync(command.Id, cancellationToken);   
        if(tag is null)
        {
            return Result<TagResponse>.Failure(new ErrorModel(ErrorType.NotFound, $"Tag with id {command.Id} not found"));
        }
        return Result<TagResponse>.Success(new TagResponse(tag.Id, tag.Name));
    }
}
