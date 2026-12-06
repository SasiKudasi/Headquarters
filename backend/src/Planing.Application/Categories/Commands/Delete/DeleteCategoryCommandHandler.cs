using Application.Shared.Abstractions;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Categories.Commands.Delete;

internal class DeleteCategoryCommandHandler(ICategoryRepository repo) : ICommandHandler<DeleteCategoryCommand>
{
    public async Task<Result> HandleAsync(DeleteCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var category = await repo.GetByIdAsync(command.Id, cancellationToken);
        if (category == null)
        {
            return Result.Failure(new ErrorModel(ErrorType.NotFound, "Category not found"));
        }

        if (!await repo.TryDeleteAsync(category, cancellationToken))
        {
            return Result.Failure(new ErrorModel(
                ErrorType.Conflict, "Move the related goals and plans before deleting this category."));
        }

        return Result.Success();
    }
}
