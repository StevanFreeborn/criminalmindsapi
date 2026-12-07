using CriminalMinds.Api.Common;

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
);
