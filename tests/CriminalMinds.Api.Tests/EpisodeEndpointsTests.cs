using System.Net;

namespace CriminalMinds.Api.Tests;

public sealed class EpisodeEndpointsTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
  private readonly HttpClient _client = factory.CreateApiClient();
  private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

  [Fact]
  public async Task GetEpisodes_ReturnsSeededEpisodes()
  {
    var response = await _client.GetAsync("/api/episodes", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    AssertionHelpers.CheckForRateLimitingHeaders(response);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Count.Should().BeGreaterThan(0);
    episodes[0].Title.Should().Be("Extreme Aggressor");
    episodes.Should().OnlyContain(episode => episode.Id != Guid.Empty);
  }

  [Fact]
  public async Task GetEpisodes_BySeason_ReturnsOnlyEpisodesFromThatSeason()
  {
    var response = await _client.GetAsync("/api/episodes?season=1", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Count.Should().Be(22);
    episodes.Should().OnlyContain(episode => episode.Season == 1);
  }

  [Fact]
  public async Task GetEpisodes_ByAirDateRange_ReturnsEpisodesWithinRange()
  {
    var response = await _client.GetAsync(
      "/api/episodes?startDate=2005-09-01&endDate=2005-12-31",
      _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
    episodes.Should().OnlyContain(episode =>
      episode.AirDate >= new DateTime(2005, 9, 1) &&
      episode.AirDate <= new DateTime(2005, 12, 31));
  }

  [Fact]
  public async Task GetEpisodes_ByTitle_ReturnsMatchingEpisodes()
  {
    var response = await _client.GetAsync("/api/episodes?title=extreme", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
    episodes!.Should().OnlyContain(episode => episode.Title!.ToLower().Contains("extreme"));
  }

  [Fact]
  public async Task GetEpisodes_BySummaryKeyword_ReturnsMatchingEpisodes()
  {
    var response = await _client.GetAsync("/api/episodes?summaryKeyword=seattle", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
    episodes!.Should().OnlyContain(episode => episode.Summary!.ToLower().Contains("seattle"));
  }

  [Fact]
  public async Task GetEpisodes_ByDirector_ReturnsMatchingEpisodes()
  {
    var response = await _client.GetAsync("/api/episodes?directedBy=shepard", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
    episodes!.Should().OnlyContain(episode => episode.DirectedBy!.ToLower().Contains("shepard"));
  }

  [Fact]
  public async Task GetEpisodes_ByWriter_ReturnsMatchingEpisodes()
  {
    var response = await _client.GetAsync("/api/episodes?writtenBy=jeff", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
    episodes.Should().OnlyContain(episode =>
      episode.WrittenBy.Any(writer => writer.ToLower().Contains("jeff")));
  }

  [Fact]
  public async Task GetEpisodes_BySeasonWriterAndDirector_ReturnsMatchingEpisode()
  {
    var response = await _client.GetAsync(
      "/api/episodes?season=1&writtenBy=jeff&directedBy=shepard",
      _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().ContainSingle();
    episodes![0].Title.Should().Be("Extreme Aggressor");
  }

  [Fact]
  public async Task GetEpisodes_ByViewerRange_ReturnsEpisodesWithinRange()
  {
    var response = await _client.GetAsync(
      "/api/episodes?viewersRangeStart=10&viewersRangeEnd=15",
      _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
    episodes.Should().OnlyContain(episode =>
      episode.UsViewersInMillions >= 10 &&
      episode.UsViewersInMillions <= 15);
  }

  [Theory]
  [InlineData("season=abc", "season")]
  [InlineData("startDate=not-a-date", "startDate")]
  [InlineData("endDate=not-a-date", "endDate")]
  [InlineData("viewersRangeStart=abc", "viewersRangeStart")]
  [InlineData("viewersRangeEnd=abc", "viewersRangeEnd")]
  public async Task GetEpisodes_WithInvalidQueryValue_ReturnsValidationProblem(string query, string key)
  {
    var response = await _client.GetAsync($"/api/episodes?{query}", _cancellationToken);

    var details = await AssertionHelpers.ReadValidationProblemAsync(response, _cancellationToken);

    details.Errors.Should().ContainKey(key);
  }

  [Fact]
  public async Task GetEpisodeByNumber_WithValidNumber_ReturnsEpisode()
  {
    var response = await _client.GetAsync("/api/episodes/1", _cancellationToken);
    var episode = await response.ReadJsonAsync<EpisodeDto>(_cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    episode.Should().NotBeNull();
    episode.NumberInSeries.Should().Be(1);
    episode.Title.Should().Be("Extreme Aggressor");
  }

  [Fact]
  public async Task GetEpisodeByNumber_SerializesAirDateInLegacyFormat()
  {
    var response = await _client.GetAsync("/api/episodes/1", _cancellationToken);

    var content = await response.Content.ReadAsStringAsync(_cancellationToken);

    content.Should().Contain("\"airDate\":\"2005-09-22T00:00:00\"");
  }

  [Fact]
  public async Task GetEpisodeByNumber_WithUnknownNumber_ReturnsNotFound()
  {
    var response = await _client.GetAsync("/api/episodes/99999", _cancellationToken);

    await AssertionHelpers.ReadProblemAsync(response, HttpStatusCode.NotFound, _cancellationToken);
  }

  [Fact]
  public async Task GetEpisodeByNumber_WithNonNumericNumber_ReturnsNotFound()
  {
    var response = await _client.GetAsync("/api/episodes/not-a-number", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
  }

  [Fact]
  public async Task GetEpisodes_WithEmptyFilters_ReturnsAllEpisodes()
  {
    var response = await _client.GetAsync(
      "/api/episodes?season=&title=&writtenBy=&startDate=",
      _cancellationToken
    );

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var episodes = await response.ReadJsonAsync<List<EpisodeDto>>(_cancellationToken);

    episodes.Should().NotBeNull();
    episodes.Should().NotBeEmpty();
  }
}
