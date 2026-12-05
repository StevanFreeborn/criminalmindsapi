using CriminalMinds.Api.Common;
using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Quotes;

internal sealed class QuoteFilter
{
  public string? Season { get; set; }

  public string? Episode { get; set; }

  public string? TextKeyword { get; set; }

  public string? Source { get; set; }

  public string? Narrator { get; set; }

  public bool TryCreate(out QuoteQuery query, out Dictionary<string, string[]> errors)
  {
    errors = [];

    query = new QuoteQuery(
      QueryParsing.Int(Season, "season", errors),
      QueryParsing.Int(Episode, "episode", errors),
      TextKeyword,
      Source,
      Narrator
    );

    return errors.Count == 0;
  }
}

internal sealed record QuoteQuery(
  int? Season,
  int? Episode,
  string? TextKeyword,
  string? Source,
  string? Narrator
);

internal sealed record QuoteResponse(
  Guid Id,
  int? Season,
  int Episode,
  string? Text,
  string? Source,
  string? Narrator
)
{
  public static QuoteResponse From(Quote quote)
  {
    ArgumentNullException.ThrowIfNull(quote);

    return new QuoteResponse(
      quote.Id,
      quote.Season,
      quote.Episode,
      quote.Text,
      quote.Source,
      quote.Narrator
    );
  }
}
