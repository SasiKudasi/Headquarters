using Planing.Application;
using Planing.Infrastructure.Database.Repositories;

namespace Planing.Web
{
    public static class WebDIExtensions
    {
        extension(IHostApplicationBuilder builder)
        {
            public IHostApplicationBuilder AddDependency()
            {
                builder.Services.AddCommandHandlers();
                builder.Services.AddQueries();
                builder.Services.AddRepositories();
                return builder;
            }
        }
    }
}
