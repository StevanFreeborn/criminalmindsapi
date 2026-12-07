using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class SeasonPage
{
  public static PageRoute Route(int season)
  {
    return PageRoute.From($"/seasons/{season}");
  }

  public static UiElement Heading(int season)
  {
    return UiElement.From($"h1:has-text('Season {season}')");
  }

  public static UiElement EpisodeCountText(int count)
  {
    return UiElement.From($"p:has-text('{count} episodes')");
  }

  public static UiElement EpisodeLink(int numberInSeries, string title)
  {
    return UiElement.From($"a[href='/episodes/{numberInSeries}']:has-text('{title}')");
  }

  public static readonly UiElement BackLink = UiElement.From("a:has-text('Back to seasons')");
}
