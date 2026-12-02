using Library.Application.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace Library.Api.Errors;

public sealed class ResourceInUseExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ResourceInUseException conflict)
            return false;

        await Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Resource in use",
            detail: conflict.Message)
            .ExecuteAsync(context);

        return true;
    }
}