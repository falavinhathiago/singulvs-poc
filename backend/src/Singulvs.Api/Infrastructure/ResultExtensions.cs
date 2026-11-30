using Microsoft.AspNetCore.Mvc;
using Singulvs.Application.Common;

namespace Singulvs.Api.Infrastructure;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result, ControllerBase controller, Func<T, IActionResult> onSuccess)
    {
        if (result.IsSuccess)
            return onSuccess(result.Value);

        var error = result.Error!;
        var status = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status400BadRequest
        };

        return controller.Problem(detail: error.Message, statusCode: status, title: error.Code);
    }
}
