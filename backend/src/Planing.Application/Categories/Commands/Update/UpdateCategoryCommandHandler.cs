using Application.Shared.Abstractions;
using Core.Shared.ResultModels;
using Core.Shared.ResultModelsl;

namespace Planing.Application.Categories.Commands.Update;

internal class UpdateCategoryCommandHandler(ICategoryRepository repo) : ICommandHandler<Guid, UpdateCategoryCommand>
{
    public async Task<Result<Guid>> HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var category = await repo.GetByIdAsync(command.Id, cancellationToken);
        if (category is null)
        {
            return Result<Guid>.Failure(new ErrorModel(ErrorType.NotFound, "Category not found"));
        }

        try
        {
            category.UpdateName(command.Name);
            if (!category.IsValid)
            {
                return Result<Guid>.Failure(category.Error!);
            }
            await repo.UpdateAsync(category, cancellationToken);
            return Result<Guid>.Success(category.Id);

        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure(new ErrorModel(ErrorType.DatabaseError, ex.Message));
        }
    }
}
