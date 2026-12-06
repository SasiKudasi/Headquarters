using Application.Shared.Abstractions;

namespace Planing.Application.Categories.Commands.Delete;

public record DeleteCategoryCommand(Guid Id) : ICommand;
