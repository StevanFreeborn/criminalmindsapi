using System.Net;

namespace CriminalMinds.Api.Tests;

public sealed class SeasonEndpointsTests(ApiWebApplicationFactory factory)
  : IClassFixture<ApiWebApplicationFactory>
{
  private readonly HttpClient _client = factory.CreateApiClient();
  private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

  [Fact]
  public async Task GetSeasons_ReturnsSeededSeasonsInOrder()
  {
    var response = await _client.GetAsync("/api/seasons", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    AssertionHelpers.CheckForRateLimitingHeaders(response);

    var seasons = await response.ReadJsonAsync<List<SeasonDto>>(_cancellationToken);

    seasons.Should().NotBeNull();
    seasons.Count.Should().BeGreaterThan(0);
    seasons.Select(season => season.SeasonNumber).Should().BeInAscendingOrder();
    seasons[0].SeasonNumber.Should().Be(1);
    seasons[0].NumberOfEpisodes.Should().Be(22);
    seasons[0].DateFirstAired.Should().Be(new DateTime(2005, 9, 22));
  }

  [Fact]
  public async Task GetSeasonByNumber_WithValidNumber_ReturnsSeason()
  {
    var response = await _client.GetAsync("/api/seasons/1", _cancellationToken);
    var season = await response.ReadJsonAsync<SeasonDto>(_cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    season.Should().NotBeNull();
    season.SeasonNumber.Should().Be(1);
  }

  [Fact]
  public async Task GetSeasonByNumber_SerializesDatesInLegacyFormat()
  {
    var response = await _client.GetAsync("/api/seasons/1", _cancellationToken);

    var content = await response.Content.ReadAsStringAsync(_cancellationToken);

    content.Should().Contain("\"dateFirstAired\":\"2005-09-22T00:00:00\"");
    content.Should().Contain("\"dateLastAired\":\"2006-05-10T00:00:00\"");
  }

  [Fact]
  public async Task GetSeasonByNumber_WithUnknownNumber_ReturnsNotFound()
  {
    var response = await _client.GetAsync("/api/seasons/9999", _cancellationToken);

    await AssertionHelpers.ReadProblemAsync(response, HttpStatusCode.NotFound, _cancellationToken);
  }
}
