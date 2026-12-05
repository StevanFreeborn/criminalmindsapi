using System.Net;

using Microsoft.AspNetCore.Mvc;

namespace CriminalMinds.Api.Tests;

internal static class AssertionHelpers
{
  public static void CheckForRateLimitingHeaders(HttpResponseMessage response)
  {
    ArgumentNullException.ThrowIfNull(response);

    response.Headers.Should().ContainKey("X-Rate-Limit-Limit");
    response.Headers.Should().ContainKey("X-Rate-Limit-Remaining");
    response.Headers.Should().ContainKey("X-Rate-Limit-Reset");
  }

  public static async Task<ValidationProblemDetails> ReadValidationProblemAsync(
    HttpResponseMessage response,
    CancellationToken cancellationToken
  )
  {
    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

    var details = await response.ReadJsonAsync<ValidationProblemDetails>(cancellationToken);

    details.Should().NotBeNull();
    details.Errors.Should().NotBeEmpty();

    return details;
  }

  public static async Task<ProblemDetails> ReadProblemAsync(
    HttpResponseMessage response,
    HttpStatusCode expectedStatusCode,
    CancellationToken cancellationToken
  )
  {
    response.StatusCode.Should().Be(expectedStatusCode);

    var details = await response.ReadJsonAsync<ProblemDetails>(cancellationToken);

    details.Should().NotBeNull();
    details.Detail.Should().NotBeNullOrWhiteSpace();

    return details;
  }
}
