using Application.Shared.Abstractions;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Tags.Commands.Update;

internal class UpdateTagCommandHandler(ITagWriteRepository repo) : ICommandHandler<Guid, UpdateTagCommand>
{
    public async Task<Result<Guid>> HandleAsync(UpdateTagCommand command, CancellationToken cancellationToken = default)
    {
        var tag = await repo.GetByIdAsync(command.Id, cancellationToken);
        if (tag is null)
        {
            return Result<Guid>.Failure(new ErrorModel(ErrorType.NotFound, "Tag not found"));
        }

        tag.UpdateName(command.Name);
        if (!tag.IsValid)
        {
            return Result<Guid>.Failure(tag.Error!);
        }

        await repo.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(tag.Id);
    }
}
