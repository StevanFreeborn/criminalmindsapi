using CriminalMinds.Api.Common;
using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Episodes;

internal sealed class EpisodeFilter
{
  public string? Season { get; set; }

  public string? StartDate { get; set; }

  public string? EndDate { get; set; }

  public string? Title { get; set; }

  public string? SummaryKeyword { get; set; }

  public string? DirectedBy { get; set; }

  public string? WrittenBy { get; set; }

  public string? ViewersRangeStart { get; set; }

  public string? ViewersRangeEnd { get; set; }

  public bool TryCreate(out EpisodeQuery query, out Dictionary<string, string[]> errors)
  {
    errors = [];

    query = new EpisodeQuery(
      QueryParsing.Int(Season, "season", errors),
      QueryParsing.Date(StartDate, "startDate", errors),
      QueryParsing.Date(EndDate, "endDate", errors),
      Title,
      SummaryKeyword,
      DirectedBy,
      WrittenBy,
      QueryParsing.Double(ViewersRangeStart, "viewersRangeStart", errors),
      QueryParsing.Double(ViewersRangeEnd, "viewersRangeEnd", errors)
    );

    return errors.Count == 0;
  }
}

internal sealed record EpisodeQuery(
  int? Season,
  DateOnly? StartDate,
  DateOnly? EndDate,
  string? Title,
  string? SummaryKeyword,
  string? DirectedBy,
  string? WrittenBy,
  double? ViewersRangeStart,
  double? ViewersRangeEnd
);

internal sealed record EpisodeResponse(
  Guid Id,
  int? Season,
  int? NumberInSeries,
  int? NumberInSeason,
  string? Title,
  string? Summary,
  string? DirectedBy,
  string[] WrittenBy,
  DateTime? AirDate,
  double? UsViewersInMillions
)
{
  public static EpisodeResponse From(Episode episode)
  {
    ArgumentNullException.ThrowIfNull(episode);

    return new EpisodeResponse(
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
      episode.AirDate?.ToDateTime(TimeOnly.MinValue),
      episode.UsViewersInMillions
    );
  }
}
