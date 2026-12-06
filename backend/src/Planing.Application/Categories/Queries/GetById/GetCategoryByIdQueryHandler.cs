using Application.Shared.Abstractions;
using Contracts.Responses;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Categories.Queries.GetById;

public sealed class GetCategoryByIdQueryHandler(ICategoryRepository repo) : IQueryHandler<CategoryResponse, GetCategoryByIdQuery>
{
    public async Task<Result<CategoryResponse>> HandleAsync(GetCategoryByIdQuery command, CancellationToken cancellationToken = default)
    {
        var category = await repo.GetByIdAsync(command.Id, cancellationToken);   
        if(category is null)
        {
            return Result<CategoryResponse>.Failure(new ErrorModel(ErrorType.NotFound, $"Category with id {command.Id} not found"));
        }
        return Result<CategoryResponse>.Success(new CategoryResponse(category.Id, category.Name));
    }
}
