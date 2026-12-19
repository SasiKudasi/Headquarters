using Application.Shared.Abstractions;

namespace Planing.Application.Tags.Commands.Create;

public record CreateTagCommand(string Name) : ICommand;
