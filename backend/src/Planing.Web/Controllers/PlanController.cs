using Microsoft.AspNetCore.Mvc;

namespace Planing.Web.Controllers
{
    [ApiController]
    public class PlanController : ControllerBase
    {
        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
        {
            return Ok();
        }

        [HttpGet("plans/{id}")]
        public async Task<IActionResult> GetPlanById([FromRoute] Guid id)
        {
            return Ok();
        }

        [HttpPost("plans")]
        public async Task<IActionResult> CreatePlan(/*[FromBody] Plan plan*/)
        {
            return Created();
        }

        [HttpPut("plans/{id}")]
        public async Task<IActionResult> UpdatePlan([FromRoute] Guid id/*, [FromBody] Plan plan*/)
        {
            return Ok();
        }

        [HttpDelete("plans/{id}")]
        public async Task<IActionResult> DeletePlan([FromRoute] Guid id)
        {
            return NoContent();
        }

        [HttpGet("plans/{planId}/items")]
        public async Task<IActionResult> GetPlanItems([FromRoute] Guid planId)
        {
            return Ok();
        }

        [HttpPost("plans/{planId}/status")]
        public async Task<IActionResult> UpdatePlanStatus([FromRoute] Guid planId/*, [FromBody] Status status*/)
        {
            return Ok();
        }


        [HttpGet("plans/{planId}/items/{itemId}")]
        public async Task<IActionResult> GetPlanItem([FromRoute] Guid planId, [FromRoute] Guid itemId)
        {
            return Ok();
        }

        [HttpPut("plans/{planId}/items/{itemId}")]
        public async Task<IActionResult> UpdatePlanItem([FromRoute] Guid planId, [FromRoute] Guid itemId/*, [FromBody] PlanItem planItem*/)
        {
            return Ok();
        }

        [HttpDelete("plans/{planId}/items/{itemId}")]
        public async Task<IActionResult> DeletePlanItem([FromRoute] Guid planId, [FromRoute] Guid itemId)
        {
            return NoContent();
        }

        [HttpPatch("plans/{planId}/items/{itemId}/status")]
        public async Task<IActionResult> UpdatePlanItemStatus([FromRoute] Guid planId, [FromRoute] Guid itemId/*, [FromBody] Status status*/)
        {
            return Ok();
        }
    }
}
