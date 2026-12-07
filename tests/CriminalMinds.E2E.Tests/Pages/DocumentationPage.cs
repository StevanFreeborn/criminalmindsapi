using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class DocumentationPage
{
  public static readonly PageRoute Route = PageRoute.From("/docs");

  public static readonly UiElement HomeLink = UiElement.From("a[href='/']:has-text('Home')");

  public static readonly UiElement CharactersGroup = UiElement.From("a[href='#tag/characters']");
}
