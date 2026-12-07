using System.Net;

namespace CriminalMinds.Api.Tests;

public sealed class QuoteEndpointsTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
  private readonly HttpClient _client = factory.CreateApiClient();
  private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

  [Fact]
  public async Task GetQuotes_ReturnsSeededQuotes()
  {
    var response = await _client.GetAsync("/api/quotes", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    AssertionHelpers.CheckForRateLimitingHeaders(response);

    var quotes = await response.ReadJsonAsync<List<QuoteDto>>(_cancellationToken);

    quotes.Should().NotBeNull();
    quotes.Count.Should().BeGreaterThan(0);
    quotes.Should().OnlyContain(quote => quote.Id != Guid.Empty);
    quotes.Should().NotContain(quote => string.IsNullOrWhiteSpace(quote.Text));
  }

  [Fact]
  public async Task GetQuotes_BySeasonAndEpisode_ReturnsMatchingQuotes()
  {
    var response = await _client.GetAsync("/api/quotes?season=1&episode=1", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var quotes = await response.ReadJsonAsync<List<QuoteDto>>(_cancellationToken);

    quotes.Should().NotBeNull();
    quotes.Should().NotBeEmpty();
    quotes.Should().OnlyContain(quote => quote.Season == 1 && quote.Episode == 1);
  }

  [Fact]
  public async Task GetQuotes_ByTextKeyword_ReturnsMatchingQuotes()
  {
    var response = await _client.GetAsync("/api/quotes?textKeyword=riddle", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var quotes = await response.ReadJsonAsync<List<QuoteDto>>(_cancellationToken);

    quotes.Should().NotBeNull();
    quotes.Should().NotBeEmpty();
    quotes!.Should().OnlyContain(quote => quote.Text!.ToLower().Contains("riddle"));
  }

  [Fact]
  public async Task GetQuotes_BySource_ReturnsMatchingQuotes()
  {
    var response = await _client.GetAsync("/api/quotes?source=emerson", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var quotes = await response.ReadJsonAsync<List<QuoteDto>>(_cancellationToken);

    quotes.Should().NotBeNull();
    quotes.Should().NotBeEmpty();
    quotes!.Should().OnlyContain(quote => quote.Source!.ToLower().Contains("emerson"));
  }

  [Fact]
  public async Task GetQuotes_BySeasonNarratorAndSource_ReturnsMatchingQuotes()
  {
    var response = await _client.GetAsync(
      "/api/quotes?season=1&narrator=gideon&source=conrad",
      _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var quotes = await response.ReadJsonAsync<List<QuoteDto>>(_cancellationToken);

    quotes.Should().NotBeEmpty();
    quotes!.Should().OnlyContain(quote =>
      quote.Season == 1 &&
      quote.Narrator!.ToLower().Contains("gideon") &&
      quote.Source!.ToLower().Contains("conrad"));
  }

  [Fact]
  public async Task GetQuotes_ByNarrator_ReturnsMatchingQuotes()
  {
    var response = await _client.GetAsync("/api/quotes?narrator=gideon", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var quotes = await response.ReadJsonAsync<List<QuoteDto>>(_cancellationToken);

    quotes.Should().NotBeNull();
    quotes.Should().NotBeEmpty();
    quotes!.Should().OnlyContain(quote => quote.Narrator!.ToLower().Contains("gideon"));
  }

  [Theory]
  [InlineData("season=abc", "season")]
  [InlineData("episode=abc", "episode")]
  public async Task GetQuotes_WithInvalidQueryValue_ReturnsValidationProblem(string query, string key)
  {
    var response = await _client.GetAsync($"/api/quotes?{query}", _cancellationToken);

    var details = await AssertionHelpers.ReadValidationProblemAsync(response, _cancellationToken);

    details.Errors.Should().ContainKey(key);
  }

  [Fact]
  public async Task GetQuoteById_WithValidId_ReturnsQuote()
  {
    var quotes = await _client.GetFromJsonAsync<List<QuoteDto>>("/api/quotes", _cancellationToken);

    quotes.Should().NotBeNull();
    var expected = quotes[0];

    var response = await _client.GetAsync($"/api/quotes/{expected.Id}", _cancellationToken);
    var quote = await response.ReadJsonAsync<QuoteDto>(_cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    quote.Should().NotBeNull();
    quote.Id.Should().Be(expected.Id);
  }

  [Fact]
  public async Task GetQuoteById_WithInvalidId_ReturnsValidationProblem()
  {
    var response = await _client.GetAsync("/api/quotes/not-a-guid", _cancellationToken);

    var details = await AssertionHelpers.ReadValidationProblemAsync(response, _cancellationToken);

    details.Errors.Should().ContainKey("id");
  }

  [Fact]
  public async Task GetQuoteById_WithUnknownId_ReturnsNotFound()
  {
    var response = await _client.GetAsync($"/api/quotes/{Guid.NewGuid()}", _cancellationToken);

    await AssertionHelpers.ReadProblemAsync(response, HttpStatusCode.NotFound, _cancellationToken);
  }
}
