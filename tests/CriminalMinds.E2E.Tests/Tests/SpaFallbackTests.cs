using CriminalMinds.E2E.Tests.Abilities;
using CriminalMinds.E2E.Tests.Affordances;
using CriminalMinds.E2E.Tests.Pages;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class SpaFallbackTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyOpenAnUnknownRoute_ThenTheySeeTheClientApp()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();
    var route = PageRoute.From("/some/unknown/route");

    var status = await browse.NavigateToAsync(route);

    status.Should().Be(200);
    await browse.Check(HomePage.HomeLink).IsVisibleAsync();
  }
}
