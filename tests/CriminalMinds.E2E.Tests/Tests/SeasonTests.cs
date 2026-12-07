using CriminalMinds.E2E.Tests.Abilities;
using CriminalMinds.E2E.Tests.Pages;

namespace CriminalMinds.E2E.Tests.Tests;

public sealed class SeasonTests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyOpenTheSeasonsPage_ThenTheySeeTheSeasonList()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.ClickAsync(HomePage.SeasonsLink);

    await browse.CheckPage().HasUrlAsync(SeasonsPage.Route);
    await browse.Check(SeasonsPage.Heading).IsVisibleAsync();
    await browse.Check(SeasonsPage.SeasonLink(1)).IsVisibleAsync();
    await browse.Check(SeasonsPage.ViewSeasonAction(1)).IsVisibleAsync();
  }

  [Fact]
  public async Task GivenAUser_WhenTheyOpenTheSeasonsPage_ThenTheCardsUseThePageWidth()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.ClickAsync(HomePage.SeasonsLink);
    await browse.Check(SeasonsPage.Heading).IsVisibleAsync();

    var card = await browse.PositionOfAsync(SeasonsPage.SeasonLink(1));

    card.X.Should().BeLessThan(50);
  }

  [Fact]
  public async Task GivenAUser_WhenTheyOpenSeasonOne_ThenTheyCanOpenAnEpisode()
  {
    var browse = User.UsesAbility<IBrowseTheWeb>();

    await browse.NavigateToAsync(HomePage.Route);
    await browse.ClickAsync(HomePage.SeasonsLink);
    await browse.ClickAsync(SeasonsPage.SeasonLink(1));

    await browse.CheckPage().HasUrlAsync(SeasonPage.Route(1));
    await browse.Check(SeasonPage.Heading(1)).IsVisibleAsync();
    await browse.Check(SeasonPage.EpisodeCountText(22)).IsVisibleAsync();
    await browse.ClickAsync(SeasonPage.EpisodeLink(1, "Extreme Aggressor"));

    await browse.CheckPage().HasUrlAsync(EpisodePage.Route(1));
    await browse.Check(EpisodePage.Heading("Extreme Aggressor")).IsVisibleAsync();
    await browse.Check(EpisodePage.Summary).HasTextAsync("When a Seattle");
    await browse.Check(EpisodePage.Director).HasTextAsync("Richard Shepard");
    await browse.Check(EpisodePage.Writer).HasTextAsync("Jeff Davis");
    await browse.Check(EpisodePage.Viewers).HasTextAsync("19.57M");
    await browse.Check(EpisodePage.BackLink).IsVisibleAsync();

    browse.CheckPage().HasNoErrors();
  }
}
