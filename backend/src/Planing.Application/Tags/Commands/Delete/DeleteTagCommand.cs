using Application.Shared.Abstractions;

namespace Planing.Application.Tags.Commands.Delete;

public record DeleteTagCommand(Guid Id) : ICommand;
