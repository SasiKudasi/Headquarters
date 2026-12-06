using Application.Shared.Abstractions;
using Core.Shared.ResultModelsl;
using System;
using System.Collections.Generic;
using System.Text;

namespace Planing.Application.Categories.Commands.Update
{
    internal class UpdateCategoryCommandHandler : ICommandHandler<Guid, UpdateCategoryCommand>
    {
        public Task<Result<Guid>> HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
