using Microsoft.Extensions.DependencyInjection;
using Planing.Application.Goals;
using Planing.Application.Tags;

namespace Planing.Infrastructure.Database.Repositories;

public static class RepositoryExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepositories()
        {
            services.AddScoped<ITagReadRepository, TagReadRepository>();
            services.AddScoped<ITagWriteRepository, TagWriteRepository>();
            services.AddScoped<IGoalReadRepository, GoalReadRepository>();
            services.AddScoped<IGoalWriteRepository, GoalWriteRepository>();

            return services;
        }
    }
}
