using CriminalMinds.E2E.Tests.Abilities;
using CriminalMinds.E2E.Tests.Pages;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class CharacterProfileTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyFilterForACharacter_ThenOnlyMatchingCharactersRemain()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.TypeAsync(HomePage.CharacterNameInput, "Gideon");

    await browse.Check(HomePage.CharacterLink("Jason Gideon")).IsVisibleAsync();
    await browse.Check(HomePage.CharacterLink("Spencer Reid")).IsHiddenAsync();
  }

  [Fact]
  public async Task GivenAUser_WhenTheyOpenACharacterProfile_ThenTheySeeBiographyAndSeasons()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.TypeAsync(HomePage.CharacterNameInput, "Gideon");
    await browse.Check(HomePage.CharacterLink("Jason Gideon")).IsVisibleAsync();
    await browse.ClickAsync(HomePage.CharacterLink("Jason Gideon"));

    await browse.Check(CharacterProfilePage.Heading("Jason Gideon")).IsVisibleAsync();
    await browse.Check(CharacterProfilePage.Biography).HasTextAsync("Jason Gideon was a criminal profiler");
    await browse.Check(CharacterProfilePage.SeasonLink(1)).IsVisibleAsync();
    await browse.Check(CharacterProfilePage.SeasonLink(3)).IsVisibleAsync();
    await browse.Check(CharacterProfilePage.Image("Jason Gideon")).HasAttributeAsync(
      "src",
      "/characters/jason-gideon.png"
    );
  }
}
