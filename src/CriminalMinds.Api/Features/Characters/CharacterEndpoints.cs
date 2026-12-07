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
    if (filter.TryCreate(out var query, out var errors) is false)
    {
      return TypedResults.ValidationProblem(errors, detail: "Invalid request");
    }

    var results = await db.Characters
      .AsNoTracking()
      .ApplyFilters(db.CharacterSeasons, query)
      .OrderBy(static character => character.SortOrder)
      .Project()
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<CharacterResponse>>(results);
  }

  private static async Task<IResult> GetCharacterByIdAsync(
    AppDbContext db,
    string id,
    CancellationToken cancellationToken
  )
  {
    if (Guid.TryParse(id, out var characterId) is false)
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
      .Where(character => character.Id == characterId)
      .Project()
      .SingleOrDefaultAsync(cancellationToken);

    return character is null
      ? TypedResults.Problem(detail: $"Could not find character {id}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(character);
  }
}
