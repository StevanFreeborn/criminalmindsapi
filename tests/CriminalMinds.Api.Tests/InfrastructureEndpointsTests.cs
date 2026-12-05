using System.Net;

namespace CriminalMinds.Api.Tests;

public sealed class InfrastructureEndpointsTests(ApiWebApplicationFactory factory)
  : IClassFixture<ApiWebApplicationFactory>
{
  private readonly HttpClient _client = factory.CreateApiClient();
  private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

  [Fact]
  public async Task Health_ReturnsHealthy()
  {
    var response = await _client.GetAsync("/health", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    using var document = await response.ReadJsonDocumentAsync(_cancellationToken);
    document.RootElement.GetProperty("status").GetString().Should().Be("healthy");
  }

  [Fact]
  public async Task OpenApi_ReturnsDocument()
  {
    var response = await _client.GetAsync("/openapi/v1.json", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    using var document = await response.ReadJsonDocumentAsync(_cancellationToken);
    document.RootElement.GetProperty("openapi").GetString().Should().StartWith("3.");

    var paths = document.RootElement.GetProperty("paths");

    paths.TryGetProperty("/api/characters", out _).Should().BeTrue();
    paths.TryGetProperty("/api/episodes", out _).Should().BeTrue();
    paths.TryGetProperty("/api/quotes", out _).Should().BeTrue();
    paths.TryGetProperty("/api/seasons", out _).Should().BeTrue();
    paths.TryGetProperty("/health", out _).Should().BeFalse();
  }

  [Fact]
  public async Task ScalarDocs_ReturnsHtml()
  {
    var response = await _client.GetAsync("/docs", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    response.Content.Headers.ContentType!.MediaType.Should().Be("text/html");

    var content = await response.Content.ReadAsStringAsync(_cancellationToken);

    content.Should().Contain("scalar");
    content.Should().Contain("criminalmindsapi");
  }

  [Fact]
  public async Task UnknownApiRoute_ReturnsProblemDetailsNotFound()
  {
    var response = await _client.GetAsync("/api/unknown", _cancellationToken);

    await AssertionHelpers.ReadProblemAsync(response, HttpStatusCode.NotFound, _cancellationToken);
  }

  [Fact]
  public async Task ApiResponse_IsCompressedWhenRequested()
  {
    using var request = new HttpRequestMessage(HttpMethod.Get, "/api/characters");
    request.Headers.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue("gzip"));

    var response = await _client.SendAsync(request, _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    response.Content.Headers.ContentEncoding.Should().Contain("gzip");
  }

  [Fact]
  public async Task SeedCommand_UsesDeterministicIds()
  {
    var first = await _client.GetFromJsonAsync<List<CharacterDto>>("/api/characters", _cancellationToken);
    var second = await _client.GetFromJsonAsync<List<CharacterDto>>("/api/characters", _cancellationToken);

    first.Should().NotBeNull();
    second.Should().NotBeNull();
    first.Select(character => character.Id).Should().Equal(second.Select(character => character.Id));
    first.Select(character => character.Id).Should().OnlyHaveUniqueItems();
  }
}

public sealed class RateLimitingTests
{
  private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

  [Fact]
  public async Task RequestsBeyondPermitLimit_ReturnTooManyRequests()
  {
    using var factory = new RateLimitedApiWebApplicationFactory();
    using var client = factory.CreateApiClient();

    var first = await client.GetAsync("/api/seasons", _cancellationToken);

    first.StatusCode.Should().Be(HttpStatusCode.OK);
    first.Headers.GetValues("X-Rate-Limit-Limit").Should().Contain("1");
    first.Headers.GetValues("X-Rate-Limit-Remaining").Should().Contain("0");

    var second = await client.GetAsync("/api/seasons", _cancellationToken);

    second.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    second.Headers.Contains("Retry-After").Should().BeTrue();

    using var document = await second.ReadJsonDocumentAsync(_cancellationToken);

    document.RootElement.GetProperty("status").GetInt32().Should().Be(429);
  }

  [Fact]
  public async Task NonApiRoutes_AreNotRateLimited()
  {
    using var factory = new RateLimitedApiWebApplicationFactory();
    using var client = factory.CreateApiClient();

    await client.GetAsync("/api/seasons", _cancellationToken);

    var health = await client.GetAsync("/health", _cancellationToken);

    health.StatusCode.Should().Be(HttpStatusCode.OK);
  }
}
