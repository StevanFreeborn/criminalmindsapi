using CriminalMinds.E2E.Tests.Abilities.Playwright;
using CriminalMinds.E2E.Tests.Actors;
using Microsoft.Playwright;

namespace CriminalMinds.E2E.Tests;

public abstract class EndToEndTest(PlaywrightFixture fixture) : IClassFixture<PlaywrightFixture>, IAsyncLifetime
{
  private IBrowserContext? _context;

  protected IPage Page { get; private set; } = null!;

  protected IActor User { get; private set; } = null!;

  protected Uri BaseUri => fixture.BaseUri;

  public async ValueTask InitializeAsync()
  {
    _context = await fixture.Browser.NewContextAsync(new BrowserNewContextOptions
    {
      BaseURL = fixture.BaseUri.ToString()
    });

    Page = await _context.NewPageAsync();
    User = TestUser.WhoCan(BrowseWithPlaywright.Using(Page, BaseUri));
  }

  public async ValueTask DisposeAsync()
  {
    if (Page is not null)
    {
      await Page.CloseAsync();
    }

    if (_context is not null)
    {
      await _context.DisposeAsync();
    }

    GC.SuppressFinalize(this);
  }
}
