using Application.Common;
using Application.DTOs.Common;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected ActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<T>.SuccessResult(result.Value));
        }

        return HandleFailure(result.Error);
    }

    protected ActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse.SuccessResult());
        }

        return HandleFailure(result.Error);
    }

    protected ActionResult HandleFailure(Error error)
    {
        var response = ApiResponse.FailureResult(error.Message, error.ValidationErrors);

        if (error.Code.Contains("NotFound"))
        {
            return NotFound(response);
        }

        if (error.Code.Contains("Unauthorized") || error.Code.Contains("Auth.Invalid"))
        {
            return Unauthorized(response);
        }

        if (error.Code.Contains("Validation") || error.Code.Contains("Exists"))
        {
            return BadRequest(response);
        }

        return BadRequest(response);
    }
}
