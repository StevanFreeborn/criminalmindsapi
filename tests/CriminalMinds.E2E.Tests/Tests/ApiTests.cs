using System.Text.Json;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class ApiTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyRequestCharacters_ThenTheyReceiveSeededDataAndRateLimitHeaders()
  {
    var response = await Page.APIRequest.GetAsync("/api/characters");

    response.Status.Should().Be(200);
    response.Headers.Should().ContainKey("x-rate-limit-limit");
    response.Headers.Should().ContainKey("x-rate-limit-remaining");
    response.Headers.Should().ContainKey("x-rate-limit-reset");

    var body = await response.JsonAsync();

    body.Should().NotBeNull();
    body.Value.ValueKind.Should().Be(JsonValueKind.Array);
    body.Value.GetArrayLength().Should().BeGreaterThan(0);
  }
}
