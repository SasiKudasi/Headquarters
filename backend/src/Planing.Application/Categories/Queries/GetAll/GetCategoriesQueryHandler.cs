

using Application.Shared.Abstractions;
using Contracts.Responses;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Categories.Queries.GetAll
{
    public sealed class GetCategoriesQueryHandler(ICategoryRepository repo) : IQueryHandler<IReadOnlyList<CategoryResponse>, GetCategoriesQuery>
    {
        public async Task<Result<IReadOnlyList<CategoryResponse>>> HandleAsync(GetCategoriesQuery command, CancellationToken cancellationToken = default)
        {
            var categories = await repo.GetAllAsync(cancellationToken);
            if (categories is null || !categories.Any())
            {
                return Result<IReadOnlyList<CategoryResponse>>.Failure(new ErrorModel(ErrorType.NotFound, "No categories found"));
            }
            var categoryResponses = categories.Select(c => new CategoryResponse(c!.Id, c.Name)).ToList();
            return Result<IReadOnlyList<CategoryResponse>>.Success(categoryResponses);
        }
    }
}
