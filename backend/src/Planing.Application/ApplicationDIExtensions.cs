using Application.Shared.Abstractions;
using Contracts.Responses;
using Microsoft.Extensions.DependencyInjection;
using Planing.Application.Categories.Commands.Create;
using Planing.Application.Categories.Commands.Delete;
using Planing.Application.Categories.Commands.Update;
using Planing.Application.Categories.Queries.GetAll;
using Planing.Application.Categories.Queries.GetById;

namespace Planing.Application;

public static class ApplicationDIExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCommandHandlers()
        {
            services.AddScoped<ICommandHandler<Guid, CreateCategoryCommand>, CreateCategoryCommandHandler>();
            services.AddScoped<ICommandHandler<DeleteCategoryCommand>, DeleteCategoryCommandHandler>();
            services.AddScoped<ICommandHandler<Guid, UpdateCategoryCommand>, UpdateCategoryCommandHandler>();
            return services;
        }

        public IServiceCollection AddQueries()
        {
            services.AddScoped<IQueryHandler<IReadOnlyList<CategoryResponse>, GetCategoriesQuery>, GetCategoriesQueryHandler>();
            services.AddScoped<IQueryHandler<CategoryResponse, GetCategoryByIdQuery>, GetCategoryByIdQueryHandler>();
            return services;
        }
    }

}
