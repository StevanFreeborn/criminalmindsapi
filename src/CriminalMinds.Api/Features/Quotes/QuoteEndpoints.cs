using CriminalMinds.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CriminalMinds.Api.Features.Quotes;

internal static class QuoteEndpoints
{
  public static void MapQuoteEndpoints(this RouteGroupBuilder api)
  {
    var group = api.MapGroup("/quotes").WithTags("Quotes");

    group
      .MapGet("/", GetQuotesAsync)
      .WithName("GetQuotes")
      .WithSummary("Gets a collection of quotes.")
      .Produces<IReadOnlyList<QuoteResponse>>()
      .ProducesValidationProblem()
      .ProducesProblem(StatusCodes.Status500InternalServerError);

    group
      .MapGet("/{id}", GetQuoteByIdAsync)
      .WithName("GetQuoteById")
      .WithSummary("Gets a quote by its id.")
      .Produces<QuoteResponse>()
      .ProducesValidationProblem()
      .ProducesProblem(StatusCodes.Status404NotFound)
      .ProducesProblem(StatusCodes.Status500InternalServerError);
  }

  private static async Task<IResult> GetQuotesAsync(
    AppDbContext db,
    [AsParameters] QuoteFilter filter,
    CancellationToken cancellationToken
  )
  {
    if (filter.TryCreate(out var query, out var errors) is false)
    {
      return TypedResults.ValidationProblem(errors, detail: "Invalid request");
    }

    var results = await db.Quotes
      .AsNoTracking()
      .ApplyFilters(query)
      .OrderBy(static quote => quote.SortOrder)
      .Project()
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<QuoteResponse>>(results);
  }

  private static async Task<IResult> GetQuoteByIdAsync(
    AppDbContext db,
    string id,
    CancellationToken cancellationToken
  )
  {
    if (Guid.TryParse(id, out var quoteId) is false)
    {
      return TypedResults.ValidationProblem(
        new Dictionary<string, string[]>
        {
          ["id"] = [$"{id} is not a valid id"]
        },
        detail: "Invalid request"
      );
    }

    var quote = await db.Quotes
      .AsNoTracking()
      .Where(quote => quote.Id == quoteId)
      .Project()
      .SingleOrDefaultAsync(cancellationToken);

    return quote is null
      ? TypedResults.Problem(detail: $"Could not find quote {id}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(quote);
  }
}
