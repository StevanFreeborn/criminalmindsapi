namespace CriminalMinds.Api.Data;

public sealed class CharacterSeason
{
  public Guid CharacterId { get; set; }

  public int SeasonNumber { get; set; }

  public Character? Character { get; set; }
}
