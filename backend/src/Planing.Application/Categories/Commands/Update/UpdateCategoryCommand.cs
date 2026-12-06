using Application.Shared.Abstractions;

namespace Planing.Application.Categories.Commands.Update;

public record UpdateCategoryCommand (Guid Id, string Name) : ICommand;
