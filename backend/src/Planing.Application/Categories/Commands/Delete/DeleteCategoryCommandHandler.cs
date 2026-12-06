using Application.Shared.Abstractions;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Categories.Commands.Delete;

internal class DeleteCategoryCommandHandler() : ICommandHandler<DeleteCategoryCommand>
{
    public Task<Result> HandleAsync(DeleteCategoryCommand command, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
