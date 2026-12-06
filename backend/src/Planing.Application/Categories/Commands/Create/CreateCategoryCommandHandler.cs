using Application.Shared.Abstractions;
using Core.Shared.ResultModelsl;
using Planing.Core.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Planing.Application.Categories.Commands.Create
{
    internal class CreateCategoryCommandHandler : ICommandHandler<Guid, CreateCategoryCommand>
    {
        public async Task<Result<Guid>> HandleAsync(CreateCategoryCommand command, CancellationToken cancellationToken = default)
        {
            var category = Category.Create(command.Name);
            if (!category.IsValid)
            {
                return Result<Guid>.Failure(category.Error!);
            }
            // repository.Add(category);
            return Result<Guid>.Success(category.Id);
        }
    }
}
