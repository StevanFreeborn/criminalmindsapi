using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Seasons;

internal sealed record SeasonResponse(
  Guid Id,
  int SeasonNumber,
  int? NumberOfEpisodes,
  DateTime? DateFirstAired,
  DateTime? DateLastAired
)
{
  public static SeasonResponse From(Season season)
  {
    ArgumentNullException.ThrowIfNull(season);

    return new SeasonResponse(
      season.Id,
      season.SeasonNumber,
      season.NumberOfEpisodes,
      season.DateFirstAired?.ToDateTime(TimeOnly.MinValue),
      season.DateLastAired?.ToDateTime(TimeOnly.MinValue)
    );
  }
}
