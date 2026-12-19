using Application.Shared.Abstractions;
using Contracts.Responses;
using Microsoft.AspNetCore.Mvc;
using Planing.Application.Tags.Commands.Create;
using Planing.Application.Tags.Commands.Delete;
using Planing.Application.Tags.Commands.Update;
using Planing.Application.Tags.Queries.GetAll;
using Planing.Application.Tags.Queries.GetById;
using Web.Shared;

namespace Planing.Web.Controllers;

[ApiController]
public class TagController : ControllerBase
{
    [HttpGet("tags")]
    public async Task<ActionResult<IReadOnlyList<TagResponse>>> GetTags(
        [FromServices] IQueryHandler<IReadOnlyList<TagResponse>, GetTagsQuery> handler,
        CancellationToken token)
    {
        var result = await handler.HandleAsync(new GetTagsQuery(), token);
        if (result.IsFailure)
        {
            return EndpointProblemHelper.HandleError(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpGet("tags/{id}")]
    public async Task<ActionResult<TagResponse>> GetTagById(
        [FromRoute] Guid id, 
        [FromServices] IQueryHandler<TagResponse, GetTagByIdQuery> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetTagByIdQuery(id), cancellationToken);
        if (result.IsFailure)
        {
            return EndpointProblemHelper.HandleError(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpPost("tags")]
    public async Task<IActionResult> CreateTag(
        [FromBody] string tagName,
        [FromServices] ICommandHandler<Guid, CreateTagCommand> commandHandler,
        CancellationToken cancellationToken)
    {
        var result = await commandHandler.HandleAsync(new CreateTagCommand(tagName), cancellationToken);
        if (result.IsFailure)
        {
            return EndpointProblemHelper.HandleError(result.Error!);
        }

        return StatusCode(StatusCodes.Status201Created, new { id = result.Value });
    }

    [HttpPut("tags/{id}")]
    public async Task<IActionResult> UpdateTag(
        [FromRoute] Guid id,
        [FromBody] string newTagName,
        [FromServices] ICommandHandler<Guid, UpdateTagCommand> commandHandler,
        CancellationToken cancellationToken)
    {
        var cmd = new UpdateTagCommand(id, newTagName);
        var result = await commandHandler.HandleAsync(cmd, cancellationToken);
        if (result.IsFailure)
        {
            return EndpointProblemHelper.HandleError(result.Error!);
        }
        return Ok();
    }

    [HttpDelete("tags/{id}")]
    public async Task<IActionResult> DeleteTag(
        [FromRoute] Guid id,
        [FromServices] ICommandHandler<DeleteTagCommand> commandHandler,
        CancellationToken cancellationToken)
    {
        var cmd = new DeleteTagCommand(id);
        var result = await commandHandler.HandleAsync(cmd, cancellationToken);
        if (result.IsFailure)
        {
            return EndpointProblemHelper.HandleError(result.Error!);
        }
        return NoContent();
    }
}
