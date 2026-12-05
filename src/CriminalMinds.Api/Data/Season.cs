namespace CriminalMinds.Api.Data;

public sealed class Season
{
  public Guid Id { get; set; }

  public int SortOrder { get; set; }

  public int SeasonNumber { get; set; }

  public int? NumberOfEpisodes { get; set; }

  public DateOnly? DateFirstAired { get; set; }

  public DateOnly? DateLastAired { get; set; }
}
