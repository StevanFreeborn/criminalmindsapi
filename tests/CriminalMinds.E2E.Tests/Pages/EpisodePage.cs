using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class EpisodePage
{
  public static PageRoute Route(int numberInSeries)
  {
    return PageRoute.From($"/episodes/{numberInSeries}");
  }

  public static UiElement Heading(string title)
  {
    return UiElement.From($"h1:has-text('{title}')");
  }

  public static readonly UiElement Summary = UiElement.From("p:has-text('When a Seattle')");

  public static readonly UiElement Director = UiElement.From("dd:has-text('Richard Shepard')");

  public static readonly UiElement Writer = UiElement.From("dd:has-text('Jeff Davis')");

  public static readonly UiElement Viewers = UiElement.From("dd:has-text('19.57M')");

  public static readonly UiElement BackLink = UiElement.From("a:has-text('Back to season')");
}
