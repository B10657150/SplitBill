using Microsoft.AspNetCore.Mvc;
using SplitBill.Api.Services;

namespace SplitBill.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult ToProblem(ErrorType? error, string? message) =>
        Problem(
            detail: message,
            statusCode: error switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unavailable => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status500InternalServerError
            });
}