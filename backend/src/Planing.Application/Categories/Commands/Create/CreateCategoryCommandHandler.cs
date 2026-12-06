using Application.Shared.Abstractions;
using Core.Shared.ResultModelsl;
using Planing.Core.Categories;

namespace Planing.Application.Categories.Commands.Create;

internal class CreateCategoryCommandHandler(ICategoryRepository repo) : ICommandHandler<Guid, CreateCategoryCommand>
{
    public async Task<Result<Guid>> HandleAsync(CreateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var category = Category.Create(command.Name);
        if (!category.IsValid)
        {
            return Result<Guid>.Failure(category.Error!);
        }
        await repo.CreateAsync(category, cancellationToken);
        return Result<Guid>.Success(category.Id);
    }
}
