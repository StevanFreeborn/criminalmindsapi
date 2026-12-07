using System.Globalization;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CriminalMinds.Api.Tests;

public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
  private readonly string _databasePath = Path.Combine(
    Path.GetTempPath(),
    "criminalmindsapi-tests",
    $"{Guid.NewGuid():N}.db"
  );

  private readonly int _permitLimit;

  public ApiWebApplicationFactory() : this(1_000_000)
  {
  }

  protected ApiWebApplicationFactory(int permitLimit)
  {
    _permitLimit = permitLimit;
  }

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    ArgumentNullException.ThrowIfNull(builder);

    builder.UseEnvironment("Testing");
    builder.UseSetting("Database:Path", _databasePath);
    builder.UseSetting("RateLimiting:PermitLimit", _permitLimit.ToString(CultureInfo.InvariantCulture));
    builder.UseSetting("RateLimiting:WindowSeconds", "86400");

    builder.ConfigureAppConfiguration((_, configuration) =>
    {
      configuration.AddInMemoryCollection(new Dictionary<string, string?>
      {
        ["Database:Path"] = _databasePath,
        ["RateLimiting:PermitLimit"] = _permitLimit.ToString(CultureInfo.InvariantCulture),
        ["RateLimiting:WindowSeconds"] = "86400"
      });
    });

    builder.ConfigureLogging(static logging => logging.ClearProviders());
  }

  protected override void Dispose(bool disposing)
  {
    base.Dispose(disposing);

    if (disposing is false)
    {
      return;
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

public sealed class RateLimitedApiWebApplicationFactory() : ApiWebApplicationFactory(permitLimit: 1);
