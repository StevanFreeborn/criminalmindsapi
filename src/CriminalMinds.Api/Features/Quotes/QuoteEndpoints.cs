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
    if (!filter.TryCreate(out var query, out var errors))
    {
      return TypedResults.ValidationProblem(errors, detail: "Invalid request");
    }

    var quotes = db.Quotes.AsNoTracking().AsQueryable();

    if (query.Season is not null)
    {
      quotes = quotes.Where(quote => quote.Season == query.Season);
    }

    if (query.Episode is not null)
    {
      quotes = quotes.Where(quote => quote.Episode == query.Episode);
    }

    if (!string.IsNullOrWhiteSpace(query.TextKeyword))
    {
      var keyword = query.TextKeyword.Trim().ToLower();

      quotes = quotes.Where(
        quote => (quote.Text ?? string.Empty).ToLower().Contains(keyword)
      );
    }

    if (!string.IsNullOrWhiteSpace(query.Source))
    {
      var source = query.Source.Trim().ToLower();

      quotes = quotes.Where(
        quote => (quote.Source ?? string.Empty).ToLower().Contains(source)
      );
    }

    if (!string.IsNullOrWhiteSpace(query.Narrator))
    {
      var narrator = query.Narrator.Trim().ToLower();

      quotes = quotes.Where(
        quote => (quote.Narrator ?? string.Empty).ToLower().Contains(narrator)
      );
    }

    var results = await quotes
      .OrderBy(static quote => quote.SortOrder)
      .ToListAsync(cancellationToken);

    return TypedResults.Ok<IReadOnlyList<QuoteResponse>>(
      results.Select(QuoteResponse.From).ToList()
    );
  }

  private static async Task<IResult> GetQuoteByIdAsync(
    AppDbContext db,
    string id,
    CancellationToken cancellationToken
  )
  {
    if (!Guid.TryParse(id, out var quoteId))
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
      .SingleOrDefaultAsync(quote => quote.Id == quoteId, cancellationToken);

    return quote is null
      ? TypedResults.Problem(detail: $"Could not find quote {id}", statusCode: StatusCodes.Status404NotFound)
      : TypedResults.Ok(QuoteResponse.From(quote));
  }
}
