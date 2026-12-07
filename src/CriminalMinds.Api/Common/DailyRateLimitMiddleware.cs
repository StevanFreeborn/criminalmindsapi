using System.Globalization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CriminalMinds.Api.Common;

internal sealed class DailyRateLimitMiddleware(
  RequestDelegate next,
  IOptionsMonitor<RateLimitOptions> options,
  DailyRateLimitStore store,
  TimeProvider timeProvider
)
{
  private const string LimitHeader = "X-Rate-Limit-Limit";
  private const string RemainingHeader = "X-Rate-Limit-Remaining";
  private const string ResetHeader = "X-Rate-Limit-Reset";

  public async Task InvokeAsync(HttpContext context)
  {
    var currentOptions = options.CurrentValue;

    if (currentOptions.Enabled is false || context.Request.Path.StartsWithSegments("/api") is false)
    {
      await next(context);
      return;
    }

    var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    var result = store.Acquire(
      key,
      currentOptions.PermitLimit,
      TimeSpan.FromSeconds(currentOptions.WindowSeconds),
      timeProvider.GetUtcNow()
    );

    context.Response.Headers[LimitHeader] = currentOptions.PermitLimit.ToString(CultureInfo.InvariantCulture);
    context.Response.Headers[RemainingHeader] = result.Remaining.ToString(CultureInfo.InvariantCulture);
    context.Response.Headers[ResetHeader] = Math.Ceiling(result.RetryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

    if (result.IsAllowed is false)
    {
      context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
      context.Response.Headers.RetryAfter = Math.Ceiling(result.RetryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

      await context.Response.WriteAsJsonAsync(
        new ProblemDetails
        {
          Status = StatusCodes.Status429TooManyRequests,
          Title = "Too many requests",
          Detail = "The rate limit for this API has been exceeded. Please try again later."
        },
        context.RequestAborted
      );

      return;
    }

    await next(context);
  }
}
