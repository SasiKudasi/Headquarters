using Microsoft.Extensions.DependencyInjection;
using Planing.Application.Categories;

namespace Planing.Infrastructure.Database.Repositories;

public static class RepositoryExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepositories()
        {
            services.AddScoped<ICategoryRepository, CategortyRepository>();


            return services;
        }
    }
}
