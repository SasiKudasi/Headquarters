using Application.Shared.Abstractions;
using Contracts.Responses;
using Microsoft.AspNetCore.Mvc;
using Planing.Application.Categories.Commands.Create;
using Planing.Application.Categories.Commands.Delete;
using Planing.Application.Categories.Commands.Update;
using Planing.Application.Categories.Queries.GetAll;
using Planing.Application.Categories.Queries.GetById;

namespace Planing.Web.Controllers
{
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpGet("categories")]
        public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetCategories(
            [FromServices] IQueryHandler<IReadOnlyList<CategoryResponse>, GetCategoriesQuery> handler,
            CancellationToken token)
        {
            var result = await handler.HandleAsync(new GetCategoriesQuery(), token);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }

            return Ok(result.Value);
        }

        [HttpGet("categories/{id}")]
        public async Task<ActionResult<CategoryResponse>> GetCategoryById(
            [FromRoute] Guid id, 
            IQueryHandler<CategoryResponse, GetCategoryByIdQuery> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(new GetCategoryByIdQuery(id), cancellationToken);
            return Ok(result);
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory(
            [FromBody] string categoryName,
            [FromServices] ICommandHandler<Guid, CreateCategoryCommand> commandHandler,
            CancellationToken cancellationToken)
        {
            var result = await commandHandler.HandleAsync(new CreateCategoryCommand(categoryName), cancellationToken);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }

            return StatusCode(StatusCodes.Status201Created, new { id = result.Value });
        }

        [HttpPut("categories/{id}")]
        public async Task<IActionResult> UpdateCategory(
            [FromRoute] Guid id, string newCategoryName,
            [FromServices] ICommandHandler<Guid, UpdateCategoryCommand> commandHandler,
            CancellationToken cancellationToken)
        {
            var cmd = new UpdateCategoryCommand(id, newCategoryName);
            var result = await commandHandler.HandleAsync(cmd, cancellationToken);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }
            return Ok();
        }

        [HttpDelete("categories/{id}")]
        public async Task<IActionResult> DeleteCategory(
            [FromRoute] Guid id,
            ICommandHandler<Guid, DeleteCategoryCommand> commandHandler,
            CancellationToken cancellationToken)
        {
            var cmd = new DeleteCategoryCommand(id);
            var result = await commandHandler.HandleAsync(cmd, cancellationToken);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }
            return NoContent();
        }

        [HttpGet("categories/{categoryId}/plans")]
        public async Task<IActionResult> GetCategoryPlans([FromRoute] Guid categoryId)
        {
            return Ok();
        }

        [HttpGet("categories/{categoryId}/goals")]
        public async Task<IActionResult> GetCategoryGoals([FromRoute] Guid categoryId)
        {
            return Ok();
        }
    }
}
