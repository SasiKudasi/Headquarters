using Application.Shared.Abstractions;
using Core.Shared.ResultModels;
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
        try
        {
            await repo.CreateAsync(category, cancellationToken);

        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure(new ErrorModel(ErrorType.DatabaseError, ex.Message));
        }
        return Result<Guid>.Success(category.Id);
    }
}
