using Application.Shared.Abstractions;
using Core.Shared.ResultModelsl;
using Planing.Core.Tags;

namespace Planing.Application.Tags.Commands.Create;

internal class CreateTagCommandHandler(ITagWriteRepository repo) : ICommandHandler<Guid, CreateTagCommand>
{
    public async Task<Result<Guid>> HandleAsync(CreateTagCommand command, CancellationToken cancellationToken = default)
    {
        var tag = Tag.Create(command.Name);
        if (!tag.IsValid)
        {
            return Result<Guid>.Failure(tag.Error!);
        }
        await repo.CreateAsync(tag, cancellationToken);
        return Result<Guid>.Success(tag.Id);
    }
}
