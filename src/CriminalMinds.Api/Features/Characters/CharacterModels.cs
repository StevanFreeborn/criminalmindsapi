using CriminalMinds.Api.Common;
using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Characters;

internal sealed class CharacterFilter
{
  public string? Name { get; set; }

  public string? ActorName { get; set; }

  public string? Season { get; set; }

  public bool TryCreate(out CharacterQuery query, out Dictionary<string, string[]> errors)
  {
    errors = [];

    query = new CharacterQuery(
      Name,
      ActorName,
      QueryParsing.Int(Season, "season", errors)
    );

    return errors.Count == 0;
  }
}

internal sealed record CharacterQuery(string? Name, string? ActorName, int? Season);

internal sealed record CharacterResponse(
  Guid Id,
  string FullName,
  string? FirstName,
  string? LastName,
  string ActorFullName,
  string? ActorFirstName,
  string? ActorLastName,
  int[] Seasons,
  string? FirstEpisode,
  string? LastEpisode,
  string? Image,
  string? Bio
)
{
  public static CharacterResponse From(Character character)
  {
    ArgumentNullException.ThrowIfNull(character);

    return new CharacterResponse(
      character.Id,
      $"{character.FirstName} {character.LastName}",
      character.FirstName,
      character.LastName,
      $"{character.ActorFirstName} {character.ActorLastName}",
      character.ActorFirstName,
      character.ActorLastName,
      character.Seasons
        .OrderBy(static season => season.SeasonNumber)
        .Select(static season => season.SeasonNumber)
        .ToArray(),
      character.FirstEpisode,
      character.LastEpisode,
      character.Image,
      character.Bio
    );
  }
}
