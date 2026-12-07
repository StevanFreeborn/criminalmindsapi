using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class SeasonsPage
{
  public static readonly PageRoute Route = PageRoute.From("/seasons");

  public static readonly UiElement Heading = UiElement.From("h1:has-text('Seasons')");

  public static UiElement SeasonLink(int season)
  {
    return UiElement.From($"a[href='/seasons/{season}']");
  }

  public static UiElement ViewSeasonAction(int season)
  {
    return UiElement.From($"a[href='/seasons/{season}']:has-text('View season details')");
  }
}
