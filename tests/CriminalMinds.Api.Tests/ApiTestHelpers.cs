using System.Globalization;
using System.Text.Json;

using Microsoft.AspNetCore.Mvc.Testing;

namespace CriminalMinds.Api.Tests;

internal static class ApiTestHelpers
{
  public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

  public static HttpClient CreateApiClient(this WebApplicationFactory<Program> factory)
  {
    var client = factory.CreateClient();
    client.DefaultRequestHeaders.Add("x-api-version", 1.ToString(CultureInfo.InvariantCulture));

    return client;
  }

  public static HttpClient CreateApiClient(this WebApplicationFactory<Program> factory, string version)
  {
    var client = factory.CreateClient();
    client.DefaultRequestHeaders.Add("x-api-version", version);

    return client;
  }

  public static async Task<T?> ReadJsonAsync<T>(this HttpResponseMessage response, CancellationToken cancellationToken)
  {
    return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
  }

  public static async Task<JsonDocument> ReadJsonDocumentAsync(
    this HttpResponseMessage response,
    CancellationToken cancellationToken
  )
  {
    var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

    return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
  }
}

internal sealed record CharacterDto(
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

internal sealed record EpisodeDto(
  Guid Id,
  int? Season,
  int? NumberInSeries,
  int? NumberInSeason,
  string? Title,
  string? Summary,
  string? DirectedBy,
  string[] WrittenBy,
  DateTime? AirDate,
  double? UsViewersInMillions
);

internal sealed record QuoteDto(
  Guid Id,
  int? Season,
  int Episode,
  string? Text,
  string? Source,
  string? Narrator
);

internal sealed record SeasonDto(
  Guid Id,
  int SeasonNumber,
  int? NumberOfEpisodes,
  DateTime? DateFirstAired,
  DateTime? DateLastAired
);
