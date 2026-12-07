using Microsoft.Playwright;

namespace CriminalMinds.E2E.Tests.Assertions.Playwright;

internal sealed class PlaywrightElementAssertions : IElementAssertions
{
  private const float Timeout = 15_000;

  private readonly ILocator _locator;

  private PlaywrightElementAssertions(ILocator locator)
  {
    _locator = locator;
  }

  public static PlaywrightElementAssertions From(ILocator locator)
  {
    return new(locator);
  }

  public async Task IsVisibleAsync()
  {
    await Microsoft.Playwright.Assertions.Expect(_locator).ToBeVisibleAsync(
      new LocatorAssertionsToBeVisibleOptions { Timeout = Timeout }
    );
  }

  public async Task IsHiddenAsync()
  {
    await Microsoft.Playwright.Assertions.Expect(_locator).ToBeHiddenAsync(
      new LocatorAssertionsToBeHiddenOptions { Timeout = Timeout }
    );
  }

  public async Task HasTextAsync(string expectedText)
  {
    await Microsoft.Playwright.Assertions.Expect(_locator).ToContainTextAsync(
      expectedText,
      new LocatorAssertionsToContainTextOptions { Timeout = Timeout }
    );
  }

  public async Task HasAttributeAsync(string name, string expectedValue)
  {
    await Microsoft.Playwright.Assertions.Expect(_locator).ToHaveAttributeAsync(
      name,
      expectedValue,
      new LocatorAssertionsToHaveAttributeOptions { Timeout = Timeout }
    );
  }

  public async Task IsLoadedImageAsync()
  {
    await Microsoft.Playwright.Assertions.Expect(_locator).ToBeVisibleAsync(
      new LocatorAssertionsToBeVisibleOptions { Timeout = Timeout }
    );

    var isLoaded = await _locator.EvaluateAsync<bool>(
      "img => Boolean(img && img.complete && img.naturalWidth > 0)"
    );

    isLoaded.Should().BeTrue();
  }
}
