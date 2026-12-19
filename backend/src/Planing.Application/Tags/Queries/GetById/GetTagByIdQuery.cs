using Application.Shared.Abstractions;

namespace Planing.Application.Tags.Queries.GetById;
public record GetTagByIdQuery(Guid Id) : IQuery;
