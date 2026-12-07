namespace CriminalMinds.Api.Common;

internal sealed class ApiVersionFilter : IEndpointFilter
{
  private const string HeaderName = "x-api-version";
  private const string SupportedVersion = "1.0";

  public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
  {
    var requestedVersion = context.HttpContext.Request.Headers[HeaderName].ToString();

    context.HttpContext.Response.Headers["api-supported-versions"] = SupportedVersion;

    if (string.IsNullOrWhiteSpace(requestedVersion) is false && requestedVersion is not ("1" or "1.0"))
    {
      return TypedResults.ValidationProblem(
        new Dictionary<string, string[]>
        {
          [HeaderName] = [$"API version '{requestedVersion}' is not supported. Supported versions: {SupportedVersion}."]
        },
        detail: "Invalid request"
      );
    }

    return await next(context);
  }
}
