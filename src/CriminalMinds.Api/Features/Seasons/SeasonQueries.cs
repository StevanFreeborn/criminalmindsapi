using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Seasons;

internal static class SeasonQueries
{
  public static IQueryable<SeasonResponse> Project(this IQueryable<Season> seasons)
  {
    ArgumentNullException.ThrowIfNull(seasons);

    return seasons.Select(static season => new SeasonResponse(
      season.Id,
      season.SeasonNumber,
      season.NumberOfEpisodes,
      season.DateFirstAired.HasValue
        ? season.DateFirstAired.Value.ToDateTime(TimeOnly.MinValue)
        : null,
      season.DateLastAired.HasValue
        ? season.DateLastAired.Value.ToDateTime(TimeOnly.MinValue)
        : null
    ));
  }
}
