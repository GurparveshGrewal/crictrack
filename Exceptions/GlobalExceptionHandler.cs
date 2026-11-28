using Microsoft.AspNetCore.Diagnostics;

namespace CricTrack.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case InvalidMatchException:
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new { error = exception.Message },
                    cancellationToken
                );
                return true;
        }

        return false;
    }
}