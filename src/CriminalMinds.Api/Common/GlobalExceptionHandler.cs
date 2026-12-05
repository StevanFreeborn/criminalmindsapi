using Microsoft.AspNetCore.Diagnostics;

namespace CriminalMinds.Api.Common;

internal sealed class GlobalExceptionHandler(
  IProblemDetailsService problemDetailsService,
  ILogger<GlobalExceptionHandler> logger
) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext,
    Exception exception,
    CancellationToken cancellationToken
  )
  {
    logger.LogError(
      exception,
      "Unhandled exception while processing {Method} {Path}",
      httpContext.Request.Method,
      httpContext.Request.Path
    );

    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

    return await problemDetailsService.TryWriteAsync(
      new ProblemDetailsContext
      {
        HttpContext = httpContext,
        Exception = exception,
        ProblemDetails =
        {
          Title = "An unexpected error occurred.",
          Detail = "An unexpected error occurred while processing the request.",
          Status = StatusCodes.Status500InternalServerError
        }
      }
    );
  }
}
