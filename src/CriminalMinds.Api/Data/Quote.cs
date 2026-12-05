namespace CriminalMinds.Api.Data;

public sealed class Quote
{
  public Guid Id { get; set; }

  public int SortOrder { get; set; }

  public int? Season { get; set; }

  public int Episode { get; set; }

  public string? Text { get; set; }

  public string? Source { get; set; }

  public string? Narrator { get; set; }
}
