using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Episodes;

internal static class EpisodeQueries
{
  public static IQueryable<Episode> ApplyFilters(
    this IQueryable<Episode> episodes,
    EpisodeQuery query
  )
  {
    ArgumentNullException.ThrowIfNull(episodes);
    ArgumentNullException.ThrowIfNull(query);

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

    if (string.IsNullOrWhiteSpace(query.Title) is false)
    {
      var title = query.Title.Trim().ToLower();

      episodes = episodes.Where(
        episode => (episode.Title ?? string.Empty).ToLower().Contains(title)
      );
    }

    if (string.IsNullOrWhiteSpace(query.SummaryKeyword) is false)
    {
      var keyword = query.SummaryKeyword.Trim().ToLower();

      episodes = episodes.Where(
        episode => (episode.Summary ?? string.Empty).ToLower().Contains(keyword)
      );
    }

    if (string.IsNullOrWhiteSpace(query.DirectedBy) is false)
    {
      var directedBy = query.DirectedBy.Trim().ToLower();

      episodes = episodes.Where(
        episode => (episode.DirectedBy ?? string.Empty).ToLower().Contains(directedBy)
      );
    }

    if (string.IsNullOrWhiteSpace(query.WrittenBy) is false)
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

    return episodes;
  }

  public static IQueryable<EpisodeResponse> Project(this IQueryable<Episode> episodes)
  {
    ArgumentNullException.ThrowIfNull(episodes);

    return episodes.Select(static episode => new EpisodeResponse(
      episode.Id,
      episode.Season,
      episode.NumberInSeries,
      episode.NumberInSeason,
      episode.Title,
      episode.Summary,
      episode.DirectedBy,
      episode.Writers
        .OrderBy(static writer => writer.Order)
        .Select(static writer => writer.Name)
        .ToArray(),
      episode.AirDate.HasValue
        ? episode.AirDate.Value.ToDateTime(TimeOnly.MinValue)
        : null,
      episode.UsViewersInMillions
    ));
  }
}
