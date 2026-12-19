using Application.Shared.Abstractions;
using Contracts.Responses;
using Microsoft.Extensions.DependencyInjection;
using Planing.Application.Tags.Commands.Create;
using Planing.Application.Tags.Commands.Delete;
using Planing.Application.Tags.Commands.Update;
using Planing.Application.Tags.Queries.GetAll;
using Planing.Application.Tags.Queries.GetById;

namespace Planing.Application;

public static class ApplicationDIExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCommandHandlers()
        {
            services.AddScoped<ICommandHandler<Guid, CreateTagCommand>, CreateTagCommandHandler>();
            services.AddScoped<ICommandHandler<DeleteTagCommand>, DeleteTagCommandHandler>();
            services.AddScoped<ICommandHandler<Guid, UpdateTagCommand>, UpdateTagCommandHandler>();
            return services;
        }

        public IServiceCollection AddQueries()
        {
            services.AddScoped<IQueryHandler<IReadOnlyList<TagResponse>, GetTagsQuery>, GetTagsQueryHandler>();
            services.AddScoped<IQueryHandler<TagResponse, GetTagByIdQuery>, GetTagByIdQueryHandler>();
            return services;
        }
    }

}
