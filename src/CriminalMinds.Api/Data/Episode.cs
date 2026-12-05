namespace CriminalMinds.Api.Data;

public sealed class Episode
{
  public Guid Id { get; set; }

  public int SortOrder { get; set; }

  public int? Season { get; set; }

  public int? NumberInSeries { get; set; }

  public int? NumberInSeason { get; set; }

  public string? Title { get; set; }

  public string? Summary { get; set; }

  public string? DirectedBy { get; set; }

  public DateOnly? AirDate { get; set; }

  public double? UsViewersInMillions { get; set; }

  public List<EpisodeWriter> Writers { get; } = [];
}
