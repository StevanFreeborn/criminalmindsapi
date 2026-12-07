using CriminalMinds.E2E.Tests.Abilities;
using CriminalMinds.E2E.Tests.Pages;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class AboutTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyOpenTheAboutPage_ThenTheySeeTheAboutContent()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.ClickAsync(HomePage.AboutLink);

    await browse.CheckPage().HasUrlAsync(AboutPage.Route);
    await browse.Check(AboutPage.Heading).IsVisibleAsync();
    await browse.Check(AboutPage.WhoHeading).IsVisibleAsync();
  }
}
