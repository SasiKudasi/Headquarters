using Microsoft.Extensions.DependencyInjection;
using Planing.Application.Tags;

namespace Planing.Infrastructure.Database.Repositories;

public static class RepositoryExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepositories()
        {
            services.AddScoped<ITagRepository, TagRepository>();


            return services;
        }
    }
}
