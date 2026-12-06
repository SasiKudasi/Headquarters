using Planing.Application;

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
                return builder;
            }
        }
    }
}
