using Application.Shared.Abstractions;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Tags.Commands.Delete;

internal class DeleteTagCommandHandler(ITagWriteRepository repo) : ICommandHandler<DeleteTagCommand>
{
    public async Task<Result> HandleAsync(DeleteTagCommand command, CancellationToken cancellationToken = default)
    {
        var tag = await repo.GetByIdAsync(command.Id, cancellationToken);
        if (tag == null)
        {
            return Result.Failure(new ErrorModel(ErrorType.NotFound, "Tag not found"));
        }

        await repo.DeleteAsync(tag, cancellationToken);

        return Result.Success();
    }
}
