using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class HomePage
{
  public static readonly PageRoute Route = PageRoute.From("/");

  public static readonly UiElement Heading = UiElement.From("h1:has-text('The Criminal Minds API')");

  public static readonly UiElement HomeLink = UiElement.From("a.nav-link[href='/']");

  public static readonly UiElement SeasonsLink = UiElement.From("a.nav-link[href='/seasons']");

  public static readonly UiElement AboutLink = UiElement.From("a.nav-link[href='/about']");

  public static readonly UiElement DocumentationLink = UiElement.From("a.nav-link[href='/docs']");

  public static readonly UiElement CharacterNameInput = UiElement.From("#character-name");

  public static readonly UiElement ActorNameInput = UiElement.From("#actor-name");

  public static readonly UiElement SeasonSelect = UiElement.From("#character-season");

  public static readonly UiElement EmptyState = UiElement.From("text=No characters match those filters.");

  public static readonly UiElement UpdatingIndicator = UiElement.From(
    "[role='status'][aria-label='Updating results']"
  );

  public static readonly UiElement ResultsArea = UiElement.From("[aria-busy]");

  public static readonly UiElement FirstCharacterCard = UiElement.From(".card");

  public static UiElement CharacterLink(string name)
  {
    return UiElement.From($"a[href^='/characters/']:has-text('{name}')");
  }
}
