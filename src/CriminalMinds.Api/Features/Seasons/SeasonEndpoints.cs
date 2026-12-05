using CriminalMinds.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CriminalMinds.Api.Features.Seasons;

internal static class SeasonEndpoints
{
  public static void MapSeasonEndpoints(this RouteGroupBuilder api)
  {
    var group = api.MapGroup("/seasons").WithTags("Seasons");

    group
      .MapGet("/", GetSeasonsAsync)
      .WithName("GetSeasons")
      .WithSummary("Gets a collection of seasons.")
      .Produces<IReadOnlyList<SeasonResponse>>()
      .ProducesProblem(StatusCodes.Status500InternalServerError);

    group
      .MapGet("/{number:int}", GetSeasonByNumberAsync)
      .WithName("GetSeasonByNumber")
      .WithSummary("Gets a season by its number.")
      .Produces<SeasonResponse>()
      .ProducesProblem(StatusCodes.Status404NotFound)
      .ProducesProblem(StatusCodes.Status500InternalServerError);
  }

  private static async Task<IResult> GetSeasonsAsync(
    AppDbContext db,
    CancellationToken cancellationToken
  )
  {
    var seasons = await db.Seasons
      .AsNoTracking()
      .OrderBy(static season => season.SeasonNumber)
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<SeasonResponse>>(
      seasons.Select(SeasonResponse.From).ToList()
    );
  }

  private static async Task<IResult> GetSeasonByNumberAsync(
    AppDbContext db,
    int number,
    CancellationToken cancellationToken
  )
  {
    var season = await db.Seasons
      .AsNoTracking()
      .SingleOrDefaultAsync(season => season.SeasonNumber == number, cancellationToken);

    return season is null
      ? TypedResults.Problem(detail: $"Could not find season {number}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(SeasonResponse.From(season));
  }
}
