using CriminalMinds.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CriminalMinds.Api.Features.Episodes;

internal static class EpisodeEndpoints
{
  public static void MapEpisodeEndpoints(this RouteGroupBuilder api)
  {
    var group = api.MapGroup("/episodes").WithTags("Episodes");

    group
      .MapGet("/", GetEpisodesAsync)
      .WithName("GetEpisodes")
      .WithSummary("Gets a collection of episodes.")
      .Produces<IReadOnlyList<EpisodeResponse>>()
      .ProducesValidationProblem()
      .ProducesProblem(StatusCodes.Status500InternalServerError);

    group
      .MapGet("/{number:int}", GetEpisodeByNumberAsync)
      .WithName("GetEpisodeByNumber")
      .WithSummary("Gets an episode by its number in the series.")
      .Produces<EpisodeResponse>()
      .ProducesProblem(StatusCodes.Status404NotFound)
      .ProducesProblem(StatusCodes.Status500InternalServerError);
  }

  private static async Task<IResult> GetEpisodesAsync(
    AppDbContext db,
    [AsParameters] EpisodeFilter filter,
    CancellationToken cancellationToken
  )
  {
    if (filter.TryCreate(out var query, out var errors) is false)
    {
      return TypedResults.ValidationProblem(errors, detail: "Invalid request");
    }

    var results = await db.Episodes
      .AsNoTracking()
      .ApplyFilters(query)
      .OrderBy(static episode => episode.SortOrder)
      .Project()
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<EpisodeResponse>>(results);
  }

  private static async Task<IResult> GetEpisodeByNumberAsync(
    AppDbContext db,
    int number,
    CancellationToken cancellationToken
  )
  {
    var episode = await db.Episodes
      .AsNoTracking()
      .Where(episode => episode.NumberInSeries == number)
      .Project()
      .SingleOrDefaultAsync(cancellationToken);

    return episode is null
      ? TypedResults.Problem(detail: $"Could not find episode {number}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(episode);
  }
}
