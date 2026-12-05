using CriminalMinds.Api.Common;
using CriminalMinds.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CriminalMinds.Api.Features.Characters;

internal static class CharacterEndpoints
{
  public static void MapCharacterEndpoints(this RouteGroupBuilder api)
  {
    var group = api.MapGroup("/characters").WithTags("Characters");

    group
      .MapGet("/", GetCharactersAsync)
      .WithName("GetCharacters")
      .WithSummary("Gets a collection of characters.")
      .Produces<IReadOnlyList<CharacterResponse>>()
      .ProducesValidationProblem()
      .ProducesProblem(StatusCodes.Status500InternalServerError);

    group
      .MapGet("/{id}", GetCharacterByIdAsync)
      .WithName("GetCharacterById")
      .WithSummary("Gets a character by its id.")
      .Produces<CharacterResponse>()
      .ProducesValidationProblem()
      .ProducesProblem(StatusCodes.Status404NotFound)
      .ProducesProblem(StatusCodes.Status500InternalServerError);
  }

  private static async Task<IResult> GetCharactersAsync(
    AppDbContext db,
    [AsParameters] CharacterFilter filter,
    CancellationToken cancellationToken
  )
  {
    if (!filter.TryCreate(out var query, out var errors))
    {
      return TypedResults.ValidationProblem(errors, detail: "Invalid request");
    }

    var characters = db.Characters
      .AsNoTracking()
      .Include(static character => character.Seasons)
      .AsQueryable();

    if (!string.IsNullOrWhiteSpace(query.Name))
    {
      var name = query.Name.Trim().ToLower();

      characters = characters.Where(
        character => (character.FirstName + " " + character.LastName).ToLower().Contains(name)
      );
    }

    if (!string.IsNullOrWhiteSpace(query.ActorName))
    {
      var actorName = query.ActorName.Trim().ToLower();

      characters = characters.Where(
        character => (character.ActorFirstName + " " + character.ActorLastName).ToLower().Contains(actorName)
      );
    }

    if (query.Season is not null)
    {
      characters = characters.Where(
        character => character.Seasons.Any(season => season.SeasonNumber == query.Season)
      );
    }

    var results = await characters
      .OrderBy(static character => character.SortOrder)
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<CharacterResponse>>(
      results.Select(CharacterResponse.From).ToList()
    );
  }

  private static async Task<IResult> GetCharacterByIdAsync(
    AppDbContext db,
    string id,
    CancellationToken cancellationToken
  )
  {
    if (!Guid.TryParse(id, out var characterId))
    {
      return TypedResults.ValidationProblem(
        new Dictionary<string, string[]>
        {
          ["id"] = [$"{id} is not a valid id"]
        },
        detail: "Invalid request"
      );
    }

    var character = await db.Characters
      .AsNoTracking()
      .Include(static character => character.Seasons)
      .SingleOrDefaultAsync(character => character.Id == characterId, cancellationToken);

    return character is null
      ? TypedResults.Problem(detail: $"Could not find character {id}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(CharacterResponse.From(character));
  }
}
