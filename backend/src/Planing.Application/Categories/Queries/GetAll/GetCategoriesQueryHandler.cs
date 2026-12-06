

using Application.Shared.Abstractions;
using Contracts.Responses;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Categories.Queries.GetAll
{
    public sealed class GetCategoriesQueryHandler : IQueryHandler<IReadOnlyList<CategoryResponse>, GetCategoriesQuery>
    {
        public async Task<Result<IReadOnlyList<CategoryResponse>>> HandleAsync(GetCategoriesQuery command, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
