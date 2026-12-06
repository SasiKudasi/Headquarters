using Microsoft.AspNetCore.Mvc;

namespace Planing.Web.Controllers
{
    [ApiController]
    public class GoalController : ControllerBase
    {
        [HttpGet("goals")]
        public async Task<IActionResult> GetGoals([FromQuery] Guid? categoryId, CancellationToken cancellationToken)
        {
            return Ok();
        }

        [HttpGet("goals/{id}")]
        public async Task<IActionResult> GetGoalById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            return Ok();
        }

        [HttpPost("goals")]
        public async Task<IActionResult> CreateGoal(/*[FromBody] Goal goal*/ CancellationToken cancellationToken)
        {
            return Created();
        }
        [HttpPut("goals/{id}")]
        public async Task<IActionResult> UpdateGoal([FromRoute] Guid id/*, [FromBody] Goal goal*/, CancellationToken cancellationToken)
        {
            return Ok();
        }

        [HttpDelete("goals/{id}")]
        public async Task<IActionResult> DeleteGoal([FromRoute] Guid id, CancellationToken cancellationToken)
        {   
            return NoContent();
        }

        [HttpGet("goals/{goalId}/plans")]
        public async Task<IActionResult> GetGoalPlans([FromRoute] Guid goalId, CancellationToken cancellationToken)
        {
            return Ok();
        }

        [HttpPatch("goals/{goalId}/status")]
        public async Task<IActionResult> UpdateGoalStatus([FromRoute] Guid goalId/*, [FromBody] Status status*/, CancellationToken cancellationToken)
        {
            return Ok();
        }
    }
}
