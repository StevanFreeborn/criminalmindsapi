using CriminalMinds.Api.Common;
using CriminalMinds.Api.Data;
using CriminalMinds.Api.Features.Characters;
using CriminalMinds.Api.Features.Episodes;
using CriminalMinds.Api.Features.Quotes;
using CriminalMinds.Api.Features.Seasons;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RateLimitOptions>(builder.Configuration.GetSection(RateLimitOptions.SectionName));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<DailyRateLimitStore>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi("v1");
builder.Services.AddResponseCompression(static options => options.EnableForHttps = true);

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
  var configuration = serviceProvider.GetRequiredService<IConfiguration>();
  var environment = serviceProvider.GetRequiredService<IHostEnvironment>();

  var configuredPath = configuration["Database:Path"] is { Length: > 0 } path
    ? path
    : "data/criminalminds.db";

  var databasePath = Path.IsPathRooted(configuredPath)
    ? configuredPath
    : Path.Combine(environment.ContentRootPath, configuredPath);

  var directory = Path.GetDirectoryName(databasePath);

  if (!string.IsNullOrEmpty(directory))
  {
    Directory.CreateDirectory(directory);
  }

  options.UseSqlite($"Data Source={databasePath}");
});

builder.Services.AddScoped<DatabaseInitializer>();

builder.Services.Configure<ForwardedHeadersOptions>(static options =>
{
  options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
  options.KnownIPNetworks.Clear();
  options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseResponseCompression();
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
  OnPrepareResponse = static context =>
  {
    if (context.Context.Request.Path.StartsWithSegments("/assets"))
    {
      context.Context.Response.Headers.CacheControl = "public,max-age=31536000,immutable";
    }
  }
});
app.UseMiddleware<DailyRateLimitMiddleware>();

var api = app.MapGroup("/api").AddEndpointFilter<ApiVersionFilter>();

api.MapCharacterEndpoints();
api.MapEpisodeEndpoints();
api.MapQuoteEndpoints();
api.MapSeasonEndpoints();

api
  .Map(
    "/{**path}",
    () => TypedResults.Problem(
      detail: "The requested API endpoint was not found.",
      statusCode: StatusCodes.Status404NotFound,
      title: "Not Found"
    )
  )
  .ExcludeFromDescription();

app
  .MapGet(
    "/health",
    async (AppDbContext db, CancellationToken cancellationToken) =>
      await db.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new HealthResponse("healthy"))
        : Results.Problem(detail: "The database is unavailable.", statusCode: StatusCodes.Status503ServiceUnavailable)
  )
  .ExcludeFromDescription();

app.MapOpenApi();

app.MapScalarApiReference("/docs", static options =>
{
  options
    .WithTitle("criminalmindsapi")
    .WithTheme(ScalarTheme.Default)
    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
    .ExpandAllTags();

  options.CustomCss = ScalarBranding.Css;
  options.HeaderContent = ScalarBranding.Header;
});

app.MapFallbackToFile("index.html");

if (args.Length > 0 && string.Equals(args[0], "seed", StringComparison.OrdinalIgnoreCase))
{
  await InitializeDatabaseAsync(app.Services, reseed: true);
  return;
}

await InitializeDatabaseAsync(app.Services, reseed: false);

await app.RunAsync();

static async Task InitializeDatabaseAsync(IServiceProvider services, bool reseed)
{
  await using var scope = services.CreateAsyncScope();
  var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
  await initializer.InitializeAsync(reseed, CancellationToken.None);
}

internal sealed record HealthResponse(string Status);

public partial class Program
{
}
