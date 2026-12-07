using CriminalMinds.E2E.Tests.Affordances;
using CriminalMinds.E2E.Tests.Assertions;
using CriminalMinds.E2E.Tests.Assertions.Playwright;
using Microsoft.Playwright;
using E2EAssertions = CriminalMinds.E2E.Tests.Assertions;

namespace CriminalMinds.E2E.Tests.Abilities.Playwright;

internal sealed class BrowseWithPlaywright : IBrowseTheWeb
{
  public string Name => "BrowseTheWeb";

  private readonly IPage _page;
  private readonly Uri _baseUri;
  private readonly List<string> _errors = [];

  private BrowseWithPlaywright(IPage page, Uri baseUri)
  {
    _page = page;
    _baseUri = baseUri;
    _page.PageError += (_, error) => _errors.Add(error);
  }

  public static BrowseWithPlaywright Using(IPage page, Uri baseUri)
  {
    return new(page, baseUri);
  }

  public async Task<int> NavigateToAsync(INavigable destination)
  {
    var response = await _page.GotoAsync(destination.Url);

    response.Should().NotBeNull();

    return response!.Status;
  }

  public Task ClickAsync(IClickable target)
  {
    return _page.ClickAsync(target.Selector);
  }

  public Task TypeAsync(ITypeable target, string text)
  {
    return _page.FillAsync(target.Selector, text);
  }

  public Task SelectAsync(ISelectable target, string value)
  {
    return _page.SelectOptionAsync(target.Selector, value);
  }

  public async Task DelayResponsesAsync(string urlContains, TimeSpan delay)
  {
    await _page.RouteAsync("**/api/**", async route =>
    {
      if (route.Request.Url.Contains(urlContains, StringComparison.Ordinal))
      {
        await Task.Delay(delay);
      }

      await route.ContinueAsync();
    });
  }

  public async Task<ElementPosition> PositionOfAsync(IPerceptible target)
  {
    var box = await _page.Locator(target.Selector).First.BoundingBoxAsync();

    box.Should().NotBeNull();

    return new ElementPosition(box!.X, box.Y, box.Width, box.Height);
  }

  public IElementAssertions Check(IPerceptible target)
  {
    var locator = _page.Locator(target.Selector);

    return PlaywrightElementAssertions.From(locator);
  }

  public E2EAssertions.IPageAssertions CheckPage()
  {
    return PlaywrightPageAssertions.From(_page, _baseUri, _errors);
  }
}
