using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Characters;

internal static class CharacterQueries
{
  public static IQueryable<Character> ApplyFilters(
    this IQueryable<Character> characters,
    IQueryable<CharacterSeason> characterSeasons,
    CharacterQuery query
  )
  {
    ArgumentNullException.ThrowIfNull(characters);
    ArgumentNullException.ThrowIfNull(characterSeasons);
    ArgumentNullException.ThrowIfNull(query);

    if (string.IsNullOrWhiteSpace(query.Name) is false)
    {
      var name = query.Name.Trim().ToLower();

      characters = characters.Where(
        character => (character.FirstName + " " + character.LastName).ToLower().Contains(name)
      );
    }

    if (string.IsNullOrWhiteSpace(query.ActorName) is false)
    {
      var actorName = query.ActorName.Trim().ToLower();

      characters = characters.Where(
        character => (character.ActorFirstName + " " + character.ActorLastName).ToLower().Contains(actorName)
      );
    }

    if (query.Season is not null)
    {
      var characterIds = characterSeasons
        .Where(season => season.SeasonNumber == query.Season)
        .Select(static season => season.CharacterId);

      characters = characters.Where(character => characterIds.Contains(character.Id));
    }

    return characters;
  }

  public static IQueryable<CharacterResponse> Project(this IQueryable<Character> characters)
  {
    ArgumentNullException.ThrowIfNull(characters);

    return characters.Select(static character => new CharacterResponse(
      character.Id,
      (character.FirstName ?? string.Empty) + " " + (character.LastName ?? string.Empty),
      character.FirstName,
      character.LastName,
      (character.ActorFirstName ?? string.Empty) + " " + (character.ActorLastName ?? string.Empty),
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
    ));
  }
}
