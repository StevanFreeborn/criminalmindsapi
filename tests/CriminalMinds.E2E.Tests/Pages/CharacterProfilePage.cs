using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class CharacterProfilePage
{
  public static UiElement Heading(string name)
  {
    return UiElement.From($"h1:has-text('{name}')");
  }

  public static UiElement Image(string name)
  {
    return UiElement.From($"img[alt='{name}']");
  }

  public static readonly UiElement Biography = UiElement.From(
    "p:has-text('Jason Gideon was a criminal profiler')"
  );

  public static UiElement SeasonLink(int season)
  {
    return UiElement.From($"a[href='/seasons/{season}']");
  }

  public static readonly UiElement BackLink = UiElement.From("a:has-text('Back to characters')");
}
