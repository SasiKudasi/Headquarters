using Core.Shared.ResultModels;
using Microsoft.AspNetCore.Mvc;

namespace Web.Shared;

public static class EndpointProblemHelper
{
    public static ActionResult HandleError(ErrorModel error) => error.Type switch
    {
        ErrorType.ValidationError => new BadRequestObjectResult(error),
        ErrorType.NotFound => new NotFoundObjectResult(error),
        ErrorType.Conflict => new ConflictObjectResult(error),
        _ => new BadRequestObjectResult(error)
    };
}
