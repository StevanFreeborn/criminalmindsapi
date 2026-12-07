using CriminalMinds.E2E.Tests.Abilities;
using CriminalMinds.E2E.Tests.Pages;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class DocumentationTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyOpenTheDocumentation_ThenTheySeeTheScalarReference()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    var status = await browse.NavigateToAsync(DocumentationPage.Route);

    status.Should().Be(200);

    await browse.Check(DocumentationPage.HomeLink).IsVisibleAsync();
    await browse.Check(DocumentationPage.CharactersGroup).IsVisibleAsync();
  }
}
