using System.Text.Json;
using System.Text.RegularExpressions;

using Microsoft.Playwright;

namespace CriminalMinds.E2E.Tests;

public sealed partial class SiteE2ETests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task HomePage_ShowsCharactersAndNavigation()
  {
    var response = await Page.GotoAsync("/");

    response.Should().NotBeNull();
    response.Status.Should().Be(200);

    (await Page.TitleAsync()).Should().Be("criminalmindsapi");

    await AssertVisibleAsync(Page.GetByRole(AriaRole.Heading, new() { Name = "The Criminal Minds API" }));
    await AssertVisibleAsync(Page.GetByRole(AriaRole.Link, new() { Name = "Home" }));
    await AssertVisibleAsync(Page.GetByRole(AriaRole.Link, new() { Name = "About" }));
    await AssertVisibleAsync(Page.GetByRole(AriaRole.Link, new() { Name = "Documentation" }).First);

    await AssertVisibleAsync(Page.GetByText("Jason Gideon"));
    await AssertVisibleAsync(Page.GetByText("Extreme Aggressor").First);
  }

  [Fact]
  public async Task AboutPage_IsReachableFromNavigation()
  {
    await Page.GotoAsync("/");

    await Page.GetByRole(AriaRole.Link, new() { Name = "About" }).ClickAsync();

    await Page.WaitForURLAsync(AboutPathRegex);
    Page.Url.Should().EndWith("/about");

    await AssertVisibleAsync(Page.GetByRole(AriaRole.Heading, new() { Name = "Wheels up..." }));
    await AssertVisibleAsync(Page.GetByRole(AriaRole.Heading, new() { Name = "Who" }));
  }

  [Fact]
  public async Task DocumentationPage_ShowsScalarReference()
  {
    var response = await Page.GotoAsync("/docs");

    response.Should().NotBeNull();
    response.Status.Should().Be(200);

    await AssertVisibleAsync(Page.GetByRole(AriaRole.Link, new() { Name = "Home" }).First);
    await AssertVisibleAsync(Page.GetByText("Characters").First);
  }

  [Fact]
  public async Task Api_ReturnsSeededCharactersWithRateLimitHeaders()
  {
    var response = await Page.APIRequest.GetAsync("/api/characters");

    response.Status.Should().Be(200);
    response.Headers.Should().ContainKey("x-rate-limit-limit");
    response.Headers.Should().ContainKey("x-rate-limit-remaining");
    response.Headers.Should().ContainKey("x-rate-limit-reset");

    var body = await response.JsonAsync();

    body.Should().NotBeNull();
    body.Value.ValueKind.Should().Be(JsonValueKind.Array);
    body.Value.GetArrayLength().Should().BeGreaterThan(0);
  }

  [Fact]
  public async Task UnknownSpaRoute_FallsBackToTheClientApp()
  {
    var response = await Page.GotoAsync("/some/unknown/route");

    response.Should().NotBeNull();
    response.Status.Should().Be(200);
    await AssertVisibleAsync(Page.GetByRole(AriaRole.Link, new() { Name = "Home" }));
  }

  private static async Task AssertVisibleAsync(ILocator locator)
  {
    await locator.WaitForAsync(new LocatorWaitForOptions
    {
      State = WaitForSelectorState.Visible,
      Timeout = 15_000
    });

    (await locator.IsVisibleAsync()).Should().BeTrue();
  }

  [GeneratedRegex("/about$")]
  private static partial Regex AboutPathRegex { get; }
}
