using CriminalMinds.Api.Data;

namespace CriminalMinds.Api.Features.Quotes;

internal static class QuoteQueries
{
  public static IQueryable<Quote> ApplyFilters(this IQueryable<Quote> quotes, QuoteQuery query)
  {
    ArgumentNullException.ThrowIfNull(quotes);
    ArgumentNullException.ThrowIfNull(query);

    if (query.Season is not null)
    {
      quotes = quotes.Where(quote => quote.Season == query.Season);
    }

    if (query.Episode is not null)
    {
      quotes = quotes.Where(quote => quote.Episode == query.Episode);
    }

    if (string.IsNullOrWhiteSpace(query.TextKeyword) is false)
    {
      var keyword = query.TextKeyword.Trim().ToLower();

      quotes = quotes.Where(
        quote => (quote.Text ?? string.Empty).ToLower().Contains(keyword)
      );
    }

    if (string.IsNullOrWhiteSpace(query.Source) is false)
    {
      var source = query.Source.Trim().ToLower();

      quotes = quotes.Where(
        quote => (quote.Source ?? string.Empty).ToLower().Contains(source)
      );
    }

    if (string.IsNullOrWhiteSpace(query.Narrator) is false)
    {
      var narrator = query.Narrator.Trim().ToLower();

      quotes = quotes.Where(
        quote => (quote.Narrator ?? string.Empty).ToLower().Contains(narrator)
      );
    }

    return quotes;
  }

  public static IQueryable<QuoteResponse> Project(this IQueryable<Quote> quotes)
  {
    ArgumentNullException.ThrowIfNull(quotes);

    return quotes.Select(static quote => new QuoteResponse(
      quote.Id,
      quote.Season,
      quote.Episode,
      quote.Text,
      quote.Source,
      quote.Narrator
    ));
  }
}
