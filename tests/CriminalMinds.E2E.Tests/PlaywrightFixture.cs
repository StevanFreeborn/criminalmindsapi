using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Playwright;

namespace CriminalMinds.E2E.Tests;

public sealed class PlaywrightFixture : IAsyncLifetime
{
  private readonly string _databasePath = Path.Combine(
    Path.GetTempPath(),
    "criminalmindsapi-e2e",
    $"{Guid.NewGuid():N}.db"
  );

  private WebApplicationFactory<Program>? _factory;
  private IPlaywright? _playwright;

  public IBrowser Browser { get; private set; } = null!;

  public Uri BaseUri { get; private set; } = null!;

  public async ValueTask InitializeAsync()
  {
    _factory = new WebApplicationFactory<Program>()
      .WithWebHostBuilder(builder =>
      {
        builder.UseEnvironment("Testing");
        builder.UseUrls("http://127.0.0.1:0");
        builder.UseSetting("Database:Path", _databasePath);
        builder.UseSetting("RateLimiting:PermitLimit", "1000000");
        builder.UseSetting("RateLimiting:WindowSeconds", "86400");
      });

    _factory.UseKestrel();
    _factory.StartServer();

    BaseUri = _factory.ClientOptions.BaseAddress;

    _playwright = await Playwright.CreateAsync();

    Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
    {
      Headless = true
    });
  }

  public async ValueTask DisposeAsync()
  {
    if (Browser is not null)
    {
      await Browser.DisposeAsync();
    }

    _playwright?.Dispose();

    if (_factory is not null)
    {
      await _factory.DisposeAsync();
    }

    DeleteIfExists(_databasePath);
    DeleteIfExists($"{_databasePath}-wal");
    DeleteIfExists($"{_databasePath}-shm");
  }

  private static void DeleteIfExists(string path)
  {
    try
    {
      if (File.Exists(path))
      {
        File.Delete(path);
      }
    }
    catch (IOException)
    {
      // The host may still hold the file briefly on Windows; the temp directory is disposable.
    }
  }
}
