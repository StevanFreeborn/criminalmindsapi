using System.Net;

namespace CriminalMinds.Api.Tests;

public sealed class CharacterEndpointsTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
  private readonly HttpClient _client = factory.CreateApiClient();
  private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

  [Fact]
  public async Task GetCharacters_ReturnsSeededCharacters()
  {
    var response = await _client.GetAsync("/api/characters", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    AssertionHelpers.CheckForRateLimitingHeaders(response);
    response.Headers.GetValues("api-supported-versions").Should().Contain("1.0");

    var characters = await response.ReadJsonAsync<List<CharacterDto>>(_cancellationToken);

    characters.Should().NotBeNull();
    characters.Count.Should().BeGreaterThan(0);
    characters[0].FullName.Should().Be("Jason Gideon");
    characters.Should().OnlyContain(character => character.Id != Guid.Empty);
    characters.Should().NotContain(character => string.IsNullOrWhiteSpace(character.FullName));
  }

  [Fact]
  public async Task GetCharacters_BySeason_ReturnsOnlyCharactersFromThatSeason()
  {
    var response = await _client.GetAsync("/api/characters?season=1", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    AssertionHelpers.CheckForRateLimitingHeaders(response);

    var characters = await response.ReadJsonAsync<List<CharacterDto>>(_cancellationToken);

    characters.Should().NotBeNull();
    characters.Count.Should().BeGreaterThan(0);
    characters.Should().OnlyContain(character => character.Seasons.Contains(1));
  }

  [Fact]
  public async Task GetCharacters_ByName_ReturnsOnlyMatchingCharacters()
  {
    var response = await _client.GetAsync("/api/characters?name=jason", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var characters = await response.ReadJsonAsync<List<CharacterDto>>(_cancellationToken);

    characters.Should().NotBeNull();
    characters.Count.Should().BeGreaterThan(0);
    characters.Should().OnlyContain(character => character.FullName.ToLower().Contains("jason"));
  }

  [Fact]
  public async Task GetCharacters_ByNameAndSeason_ReturnsMatchingCharacters()
  {
    var response = await _client.GetAsync("/api/characters?name=jason&season=1", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var characters = await response.ReadJsonAsync<List<CharacterDto>>(_cancellationToken);

    characters.Should().ContainSingle();
    characters![0].FullName.Should().Be("Jason Gideon");
  }

  [Fact]
  public async Task GetCharacters_ByActorName_ReturnsOnlyMatchingCharacters()
  {
    var response = await _client.GetAsync("/api/characters?actorName=mandy", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);

    var characters = await response.ReadJsonAsync<List<CharacterDto>>(_cancellationToken);

    characters.Should().NotBeNull();
    characters.Count.Should().BeGreaterThan(0);
    characters.Should().OnlyContain(character => character.ActorFullName.ToLower().Contains("mandy"));
  }

  [Fact]
  public async Task GetCharacters_WithInvalidSeason_ReturnsValidationProblem()
  {
    var response = await _client.GetAsync("/api/characters?season=test", _cancellationToken);

    var details = await AssertionHelpers.ReadValidationProblemAsync(response, _cancellationToken);

    details.Errors.Should().ContainKey("season");
  }

  [Fact]
  public async Task GetCharacterById_WithValidId_ReturnsCharacter()
  {
    var characters = await _client.GetFromJsonAsync<List<CharacterDto>>("/api/characters", _cancellationToken);

    characters.Should().NotBeNull();
    var expected = characters[0];

    var response = await _client.GetAsync($"/api/characters/{expected.Id}", _cancellationToken);
    var character = await response.ReadJsonAsync<CharacterDto>(_cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    character.Should().NotBeNull();
    character.Id.Should().Be(expected.Id);
  }

  [Theory]
  [InlineData("1")]
  [InlineData("not-a-guid")]
  public async Task GetCharacterById_WithInvalidId_ReturnsValidationProblem(string id)
  {
    var response = await _client.GetAsync($"/api/characters/{id}", _cancellationToken);

    var details = await AssertionHelpers.ReadValidationProblemAsync(response, _cancellationToken);

    details.Errors.Should().ContainKey("id");
  }

  [Fact]
  public async Task GetCharacterById_WithUnknownId_ReturnsNotFound()
  {
    var response = await _client.GetAsync($"/api/characters/{Guid.NewGuid()}", _cancellationToken);

    await AssertionHelpers.ReadProblemAsync(response, HttpStatusCode.NotFound, _cancellationToken);
  }

  [Fact]
  public async Task GetCharacters_WithUnsupportedApiVersion_ReturnsValidationProblem()
  {
    using var client = factory.CreateApiClient("2");

    var response = await client.GetAsync("/api/characters", _cancellationToken);

    var details = await AssertionHelpers.ReadValidationProblemAsync(response, _cancellationToken);

    details.Errors.Should().ContainKey("x-api-version");
  }

  [Fact]
  public async Task GetCharacters_WithExplicitSupportedApiVersion_ReturnsOk()
  {
    using var client = factory.CreateApiClient("1.0");

    var response = await client.GetAsync("/api/characters", _cancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
  }
}
