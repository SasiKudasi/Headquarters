using Application.Shared.Abstractions;

namespace Planing.Application.Categories.Queries.GetById;
public record GetCategoryByIdQuery(Guid Id) : IQuery;
