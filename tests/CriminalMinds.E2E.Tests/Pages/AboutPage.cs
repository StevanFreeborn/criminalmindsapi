using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Pages;

internal static class AboutPage
{
  public static readonly PageRoute Route = PageRoute.From("/about");

  public static readonly UiElement Heading = UiElement.From("h1:has-text('Wheels up...')");

  public static readonly UiElement WhoHeading = UiElement.From("h4:has-text('Who')");
}
