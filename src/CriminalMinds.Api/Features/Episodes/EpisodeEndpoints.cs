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
    if (!filter.TryCreate(out var query, out var errors))
    {
      return TypedResults.ValidationProblem(errors, detail: "Invalid request");
    }

    var episodes = db.Episodes
      .AsNoTracking()
      .Include(static episode => episode.Writers)
      .AsQueryable();

    if (query.Season is not null)
    {
      episodes = episodes.Where(episode => episode.Season == query.Season);
    }

    if (query.StartDate is not null)
    {
      episodes = episodes.Where(episode => episode.AirDate >= query.StartDate);
    }

    if (query.EndDate is not null)
    {
      episodes = episodes.Where(episode => episode.AirDate <= query.EndDate);
    }

    if (!string.IsNullOrWhiteSpace(query.Title))
    {
      var title = query.Title.Trim().ToLower();

      episodes = episodes.Where(
        episode => (episode.Title ?? string.Empty).ToLower().Contains(title)
      );
    }

    if (!string.IsNullOrWhiteSpace(query.SummaryKeyword))
    {
      var keyword = query.SummaryKeyword.Trim().ToLower();

      episodes = episodes.Where(
        episode => (episode.Summary ?? string.Empty).ToLower().Contains(keyword)
      );
    }

    if (!string.IsNullOrWhiteSpace(query.DirectedBy))
    {
      var directedBy = query.DirectedBy.Trim().ToLower();

      episodes = episodes.Where(
        episode => (episode.DirectedBy ?? string.Empty).ToLower().Contains(directedBy)
      );
    }

    if (!string.IsNullOrWhiteSpace(query.WrittenBy))
    {
      var writtenBy = query.WrittenBy.Trim().ToLower();

      episodes = episodes.Where(
        episode => episode.Writers.Any(writer => writer.Name.ToLower().Contains(writtenBy))
      );
    }

    if (query.ViewersRangeStart is not null)
    {
      episodes = episodes.Where(
        episode => episode.UsViewersInMillions >= query.ViewersRangeStart
      );
    }

    if (query.ViewersRangeEnd is not null)
    {
      episodes = episodes.Where(
        episode => episode.UsViewersInMillions <= query.ViewersRangeEnd
      );
    }

    var results = await episodes
      .OrderBy(static episode => episode.SortOrder)
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<EpisodeResponse>>(
      results.Select(EpisodeResponse.From).ToList()
    );
  }

  private static async Task<IResult> GetEpisodeByNumberAsync(
    AppDbContext db,
    int number,
    CancellationToken cancellationToken
  )
  {
    var episode = await db.Episodes
      .AsNoTracking()
      .Include(static episode => episode.Writers)
      .SingleOrDefaultAsync(episode => episode.NumberInSeries == number, cancellationToken);

    return episode is null
      ? TypedResults.Problem(detail: $"Could not find episode {number}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(EpisodeResponse.From(episode));
  }
}
