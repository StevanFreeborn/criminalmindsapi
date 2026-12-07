using CriminalMinds.E2E.Tests.Abilities;
using CriminalMinds.E2E.Tests.Affordances;
using CriminalMinds.E2E.Tests.Pages;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class HomeTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyVisitTheHomePage_ThenTheySeeTheRosterAndNavigation()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    var status = await browse.NavigateToAsync(HomePage.Route);

    status.Should().Be(200);

    await browse.CheckPage().HasTitleAsync("criminalmindsapi");
    await browse.Check(HomePage.Heading).IsVisibleAsync();
    await browse.Check(HomePage.HomeLink).IsVisibleAsync();
    await browse.Check(HomePage.SeasonsLink).IsVisibleAsync();
    await browse.Check(HomePage.AboutLink).IsVisibleAsync();
    await browse.Check(HomePage.DocumentationLink).IsVisibleAsync();
    await browse.Check(HomePage.CharacterLink("Jason Gideon")).IsVisibleAsync();

    browse.CheckPage().HasNoErrors();
  }

  [Fact]
  public async Task GivenAUser_WhenTheyFilterBySeason_ThenTheRosterAndUrlReflectTheSelection()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);

    await browse.Check(HomePage.SeasonSelect).HasTextAsync("All seasons");
    await browse.Check(HomePage.SeasonSelect).HasTextAsync("Season 2");

    await browse.SelectAsync(HomePage.SeasonSelect, "2");

    await browse.CheckPage().HasUrlAsync(PageRoute.From("/?season=2"));
    await browse.Check(HomePage.CharacterLink("Jason Gideon")).IsVisibleAsync();

    browse.CheckPage().HasNoErrors();
  }

  [Fact]
  public async Task GivenAUser_WhenAFilteredRequestIsInFlight_ThenTheRosterDoesNotShift()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.Check(HomePage.CharacterLink("Jason Gideon")).IsVisibleAsync();

    var before = await browse.PositionOfAsync(HomePage.CharacterLink("Jason Gideon"));

    await browse.DelayResponsesAsync("/api/characters?name=", TimeSpan.FromSeconds(1));
    await browse.TypeAsync(HomePage.CharacterNameInput, "G");

    await browse.Check(HomePage.UpdatingIndicator).IsVisibleAsync();

    var results = await browse.PositionOfAsync(HomePage.ResultsArea);
    var indicator = await browse.PositionOfAsync(HomePage.UpdatingIndicator);
    var card = await browse.PositionOfAsync(HomePage.FirstCharacterCard);
    var during = await browse.PositionOfAsync(HomePage.CharacterLink("Jason Gideon"));

    during.Y.Should().Be(before.Y);
    indicator.Y.Should().BeGreaterThanOrEqualTo(results.Y);
    indicator.Right.Should().BeLessThanOrEqualTo(results.Right);
    indicator.X.Should().BeGreaterThan(results.X + (results.Width / 2));
    indicator.Bottom.Should().BeLessThan(card.Y);
  }

  [Fact]
  public async Task GivenAUser_OnAWideScreen_ThenTheSeasonSelectorIsWideEnoughToRead()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.Check(HomePage.SeasonSelect).HasTextAsync("All seasons");

    var select = await browse.PositionOfAsync(HomePage.SeasonSelect);

    select.Width.Should().BeGreaterThan(200);
  }

  [Fact]
  public async Task GivenAUser_ThenTheFiltersHaveSpaceAboveTheCards()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.Check(HomePage.SeasonSelect).HasTextAsync("All seasons");

    var select = await browse.PositionOfAsync(HomePage.SeasonSelect);
    var results = await browse.PositionOfAsync(HomePage.ResultsArea);

    (results.Y - select.Bottom).Should().BeGreaterThanOrEqualTo(20);
  }
}
