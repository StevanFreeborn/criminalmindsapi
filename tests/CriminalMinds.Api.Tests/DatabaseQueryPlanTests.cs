using CriminalMinds.Api.Data;
using CriminalMinds.Api.Features.Characters;
using CriminalMinds.Api.Features.Episodes;
using CriminalMinds.Api.Features.Seasons;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CriminalMinds.Api.Tests;

public sealed class DatabaseQueryPlanTests(ApiWebApplicationFactory factory)
  : IClassFixture<ApiWebApplicationFactory>
{
  [Fact]
  public async Task EpisodeSeasonQuery_UsesSeasonSortOrderIndex()
  {
    await using var scope = factory.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var sql = db.Episodes
      .Where(static episode => episode.Season == 1)
      .OrderBy(static episode => episode.SortOrder)
      .Project()
      .ToQueryString();

    var plan = await ExplainAsync(db, sql, TestContext.Current.CancellationToken);

    plan.Should().Contain("IX_Episodes_Season_SortOrder");
  }

  [Fact]
  public async Task CharacterSeasonQuery_UsesSeasonCharacterIndex()
  {
    await using var scope = factory.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var seasonCharacterIds = db.CharacterSeasons
      .Where(static season => season.SeasonNumber == 1)
      .Select(static season => season.CharacterId);

    var sql = db.Characters
      .Where(character => seasonCharacterIds.Contains(character.Id))
      .Project()
      .ToQueryString();

    var plan = await ExplainAsync(db, sql, TestContext.Current.CancellationToken);

    plan.Should().Contain("IX_CharacterSeasons_SeasonNumber_CharacterId");
  }

  [Fact]
  public async Task SeasonListQuery_UsesSeasonNumberIndex()
  {
    await using var scope = factory.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var sql = db.Seasons
      .AsNoTracking()
      .OrderBy(static season => season.SeasonNumber)
      .Project()
      .ToQueryString();

    var plan = await ExplainAsync(db, sql, TestContext.Current.CancellationToken);

    plan.Should().Contain("IX_Seasons_SeasonNumber");
  }

  private static async Task<string> ExplainAsync(
    AppDbContext db,
    string sql,
    CancellationToken cancellationToken
  )
  {
    await db.Database.OpenConnectionAsync(cancellationToken);

    await using var command = db.Database.GetDbConnection().CreateCommand();

#pragma warning disable CA2100 // The SQL is supplied by this test, not user input.
    command.CommandText = $"EXPLAIN QUERY PLAN {sql}";
#pragma warning restore CA2100

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);
    var details = new List<string>();

    while (await reader.ReadAsync(cancellationToken))
    {
      details.Add(reader.GetString(3));
    }

    return string.Join(Environment.NewLine, details);
  }
}
