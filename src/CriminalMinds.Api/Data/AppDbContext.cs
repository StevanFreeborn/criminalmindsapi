using Microsoft.EntityFrameworkCore;

namespace CriminalMinds.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public DbSet<Season> Seasons => Set<Season>();

  public DbSet<Episode> Episodes => Set<Episode>();

  public DbSet<EpisodeWriter> EpisodeWriters => Set<EpisodeWriter>();

  public DbSet<Quote> Quotes => Set<Quote>();

  public DbSet<Character> Characters => Set<Character>();

  public DbSet<CharacterSeason> CharacterSeasons => Set<CharacterSeason>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    ArgumentNullException.ThrowIfNull(modelBuilder);

    modelBuilder.Entity<Season>(static entity =>
    {
      entity.ToTable("Seasons");
      entity.HasKey(static season => season.Id);
      entity.Property(static season => season.Id).ValueGeneratedNever();
      entity.HasIndex(static season => season.SeasonNumber).IsUnique();
    });

    modelBuilder.Entity<Episode>(static entity =>
    {
      entity.ToTable("Episodes");
      entity.HasKey(static episode => episode.Id);
      entity.Property(static episode => episode.Id).ValueGeneratedNever();
      entity.HasIndex(static episode => episode.NumberInSeries).IsUnique();
      entity.HasIndex(static episode => new { episode.Season, episode.SortOrder });
      entity
        .HasMany(static episode => episode.Writers)
        .WithOne(static writer => writer.Episode)
        .HasForeignKey(static writer => writer.EpisodeId)
        .OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<EpisodeWriter>(static entity =>
    {
      entity.ToTable("EpisodeWriters");
      entity.HasKey(static writer => new { writer.EpisodeId, writer.Order });
      entity.Property(static writer => writer.Name).IsRequired();
    });

    modelBuilder.Entity<Quote>(static entity =>
    {
      entity.ToTable("Quotes");
      entity.HasKey(static quote => quote.Id);
      entity.Property(static quote => quote.Id).ValueGeneratedNever();
      entity.HasIndex(static quote => new { quote.Season, quote.Episode });
    });

    modelBuilder.Entity<Character>(static entity =>
    {
      entity.ToTable("Characters");
      entity.HasKey(static character => character.Id);
      entity.Property(static character => character.Id).ValueGeneratedNever();
      entity.HasIndex(static character => new { character.FirstName, character.LastName }).IsUnique();
      entity
        .HasMany(static character => character.Seasons)
        .WithOne(static season => season.Character)
        .HasForeignKey(static season => season.CharacterId)
        .OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<CharacterSeason>(static entity =>
    {
      entity.ToTable("CharacterSeasons");
      entity.HasKey(static season => new { season.CharacterId, season.SeasonNumber });
      entity.HasIndex(static season => new { season.SeasonNumber, season.CharacterId });
    });
  }
}
