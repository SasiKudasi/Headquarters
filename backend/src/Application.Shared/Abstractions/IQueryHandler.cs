using Core.Shared.ResultModelsl;

namespace Application.Shared.Abstractions;

public interface IQueryHandler<TResponse, in TQuery> where TQuery : IQuery
{
    Task<Result<TResponse>> HandleAsync(TQuery command, CancellationToken cancellationToken = default);

}
