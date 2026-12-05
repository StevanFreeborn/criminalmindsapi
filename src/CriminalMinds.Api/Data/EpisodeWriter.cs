namespace CriminalMinds.Api.Data;

public sealed class EpisodeWriter
{
  public Guid EpisodeId { get; set; }

  public int Order { get; set; }

  public string Name { get; set; } = string.Empty;

  public Episode? Episode { get; set; }
}
