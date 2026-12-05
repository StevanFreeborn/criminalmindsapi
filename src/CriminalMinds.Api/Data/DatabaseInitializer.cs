using Microsoft.EntityFrameworkCore;

namespace CriminalMinds.Api.Data;

internal sealed class DatabaseInitializer(
  AppDbContext db,
  ILogger<DatabaseInitializer> logger
)
{
  public async Task InitializeAsync(bool reseed, CancellationToken cancellationToken)
  {
    await db.Database.MigrateAsync(cancellationToken);

    if (reseed)
    {
      await ClearAsync(cancellationToken);
    }

    if (await db.Seasons.AnyAsync(cancellationToken))
    {
      return;
    }

    await SeedDataLoader.SeedAsync(db, cancellationToken);

    logger.LogInformation("Seeded the criminalmindsapi database.");
  }

  private async Task ClearAsync(CancellationToken cancellationToken)
  {
    await db.CharacterSeasons.ExecuteDeleteAsync(cancellationToken);
    await db.EpisodeWriters.ExecuteDeleteAsync(cancellationToken);
    await db.Characters.ExecuteDeleteAsync(cancellationToken);
    await db.Episodes.ExecuteDeleteAsync(cancellationToken);
    await db.Quotes.ExecuteDeleteAsync(cancellationToken);
    await db.Seasons.ExecuteDeleteAsync(cancellationToken);
  }
}
