using Application.Shared.Abstractions;

namespace Planing.Application.Categories.Commands.Create;

public record CreateCategoryCommand(string Name) : ICommand;
