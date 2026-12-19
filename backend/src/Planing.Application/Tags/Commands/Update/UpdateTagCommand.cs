using Application.Shared.Abstractions;

namespace Planing.Application.Tags.Commands.Update;

public record UpdateTagCommand (Guid Id, string Name) : ICommand;
