using System.Text.Json;

using CriminalMinds.Api.Common;

namespace CriminalMinds.Api.Data;

internal sealed class SeedDataLoader
{
  private static readonly JsonSerializerOptions SerializerOptions = new()
  {
    PropertyNameCaseInsensitive = true
  };

  public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(db);

    var seasonSeeds = await ReadAsync<SeasonSeed>("seasons.json", cancellationToken);
    var episodeSeeds = await ReadAsync<EpisodeSeed>("episodes.json", cancellationToken);
    var quoteSeeds = await ReadAsync<QuoteSeed>("quotes.json", cancellationToken);
    var characterSeeds = await ReadAsync<CharacterSeed>("characters.json", cancellationToken);

    var seasons = seasonSeeds
      .Select((seed, index) => new Season
      {
        Id = DeterministicGuid.From($"season:{seed.SeasonNumber}"),
        SortOrder = index,
        SeasonNumber = seed.SeasonNumber,
        NumberOfEpisodes = seed.NumberOfEpisodes,
        DateFirstAired = seed.DateFirstAired,
        DateLastAired = seed.DateLastAired
      })
      .ToList();

    var episodes = episodeSeeds
      .Select((seed, index) =>
      {
        var episode = new Episode
        {
          Id = DeterministicGuid.From($"episode:{seed.NumberInSeries}"),
          SortOrder = index,
          Season = seed.Season,
          NumberInSeries = seed.NumberInSeries,
          NumberInSeason = seed.NumberInSeason,
          Title = seed.Title,
          Summary = seed.Summary,
          DirectedBy = seed.DirectedBy,
          AirDate = seed.AirDate,
          UsViewersInMillions = seed.UsViewersInMillions
        };

        var writers = seed.WrittenBy ?? [];

        for (var writerIndex = 0; writerIndex < writers.Length; writerIndex++)
        {
          episode.Writers.Add(new EpisodeWriter
          {
            EpisodeId = episode.Id,
            Order = writerIndex,
            Name = writers[writerIndex]
          });
        }

        return episode;
      })
      .ToList();

    var quotes = quoteSeeds
      .Select((seed, index) => new Quote
      {
        Id = DeterministicGuid.From($"quote:{seed.Season}:{seed.Episode}:{seed.Text}"),
        SortOrder = index,
        Season = seed.Season,
        Episode = seed.Episode,
        Text = seed.Text,
        Source = seed.Source,
        Narrator = seed.Narrator
      })
      .ToList();

    var characters = characterSeeds
      .Select((seed, index) =>
      {
        var character = new Character
        {
          Id = DeterministicGuid.From($"character:{seed.FirstName} {seed.LastName}"),
          SortOrder = index,
          FirstName = seed.FirstName,
          LastName = seed.LastName,
          ActorFirstName = seed.ActorFirstName,
          ActorLastName = seed.ActorLastName,
          FirstEpisode = seed.FirstEpisode,
          LastEpisode = seed.LastEpisode,
          Image = NormalizeImage(seed.Image),
          Bio = seed.Bio
        };

        foreach (var seasonNumber in (seed.Seasons ?? []).Order())
        {
          character.Seasons.Add(new CharacterSeason
          {
            CharacterId = character.Id,
            SeasonNumber = seasonNumber
          });
        }

        return character;
      })
      .ToList();

    db.Seasons.AddRange(seasons);
    db.Episodes.AddRange(episodes);
    db.Quotes.AddRange(quotes);
    db.Characters.AddRange(characters);

    await db.SaveChangesAsync(cancellationToken);
  }

  private static async Task<List<T>> ReadAsync<T>(string fileName, CancellationToken cancellationToken)
  {
    var assembly = typeof(SeedDataLoader).Assembly;
    var resourceName = $"CriminalMinds.Api.Seed.Data.{fileName}";

    await using var stream = assembly.GetManifestResourceStream(resourceName)
      ?? throw new InvalidOperationException($"Embedded seed resource '{resourceName}' was not found.");

    var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, SerializerOptions, cancellationToken);

    return items ?? [];
  }

  private static string? NormalizeImage(string? image)
  {
    if (string.IsNullOrWhiteSpace(image))
    {
      return image;
    }

    return Uri.TryCreate(image, UriKind.Absolute, out var uri) ? uri.AbsolutePath : image;
  }

  private sealed class SeasonSeed
  {
    public int SeasonNumber { get; init; }

    public int? NumberOfEpisodes { get; init; }

    public DateOnly? DateFirstAired { get; init; }

    public DateOnly? DateLastAired { get; init; }
  }

  private sealed class EpisodeSeed
  {
    public int? Season { get; init; }

    public int? NumberInSeries { get; init; }

    public int? NumberInSeason { get; init; }

    public string? Title { get; init; }

    public string? Summary { get; init; }

    public string? DirectedBy { get; init; }

    public string[]? WrittenBy { get; init; }

    public DateOnly? AirDate { get; init; }

    public double? UsViewersInMillions { get; init; }
  }

  private sealed class QuoteSeed
  {
    public int? Season { get; init; }

    public int Episode { get; init; }

    public string? Text { get; init; }

    public string? Source { get; init; }

    public string? Narrator { get; init; }
  }

  private sealed class CharacterSeed
  {
    public string? FirstName { get; init; }

    public string? LastName { get; init; }

    public string? ActorFirstName { get; init; }

    public string? ActorLastName { get; init; }

    public int[]? Seasons { get; init; }

    public string? FirstEpisode { get; init; }

    public string? LastEpisode { get; init; }

    public string? Image { get; init; }

    public string? Bio { get; init; }
  }
}
