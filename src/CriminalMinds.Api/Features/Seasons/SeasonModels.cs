namespace CriminalMinds.Api.Features.Seasons;

internal sealed record SeasonResponse(
  Guid Id,
  int SeasonNumber,
  int? NumberOfEpisodes,
  DateTime? DateFirstAired,
  DateTime? DateLastAired
);
