namespace CriminalMinds.Api.Data;

public sealed class Character
{
  public Guid Id { get; set; }

  public int SortOrder { get; set; }

  public string? FirstName { get; set; }

  public string? LastName { get; set; }

  public string? ActorFirstName { get; set; }

  public string? ActorLastName { get; set; }

  public string? FirstEpisode { get; set; }

  public string? LastEpisode { get; set; }

  public string? Image { get; set; }

  public string? Bio { get; set; }

  public List<CharacterSeason> Seasons { get; } = [];
}
