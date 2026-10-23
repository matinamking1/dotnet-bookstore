using Common.Application;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Shared
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult Read<T>(T? result) => result == null ? NotFound() : Ok(result);
        protected IActionResult Write(OperationResult result, bool created = false) => result.Status switch
        {
            OperationResultStatus.Success => created ? StatusCode(201, result) : NoContent(),
            OperationResultStatus.NotFound => NotFound(new ProblemDetails { Status = 404, Title = "Resource not found." }),
            _ => BadRequest(new ProblemDetails { Status = 400, Title = result.Message })
        };
        protected IActionResult Write<T>(OperationResult<T> result, bool created = false) => result.Status switch
        {
            OperationResultStatus.Success => StatusCode(created ? 201 : 200, result.Data),
            OperationResultStatus.NotFound => NotFound(new ProblemDetails { Status = 404, Title = "Resource not found." }),
            _ => BadRequest(new ProblemDetails { Status = 400, Title = result.Message })
        };
    }
}
