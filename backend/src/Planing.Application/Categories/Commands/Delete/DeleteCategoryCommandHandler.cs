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

        try
        {
            await repo.DeleteAsync(category, cancellationToken);
        }
        catch (Exception ex)
        {
            return Result.Failure(new ErrorModel(ErrorType.DatabaseError, ex.Message));
        }

        return Result.Success();
    }
}
