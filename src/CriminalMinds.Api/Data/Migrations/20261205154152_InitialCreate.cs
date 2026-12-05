using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CriminalMinds.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261205154152_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Characters",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                FirstName = table.Column<string>(type: "TEXT", nullable: true),
                LastName = table.Column<string>(type: "TEXT", nullable: true),
                ActorFirstName = table.Column<string>(type: "TEXT", nullable: true),
                ActorLastName = table.Column<string>(type: "TEXT", nullable: true),
                FirstEpisode = table.Column<string>(type: "TEXT", nullable: true),
                LastEpisode = table.Column<string>(type: "TEXT", nullable: true),
                Image = table.Column<string>(type: "TEXT", nullable: true),
                Bio = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Characters", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Episodes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                Season = table.Column<int>(type: "INTEGER", nullable: true),
                NumberInSeries = table.Column<int>(type: "INTEGER", nullable: true),
                NumberInSeason = table.Column<int>(type: "INTEGER", nullable: true),
                Title = table.Column<string>(type: "TEXT", nullable: true),
                Summary = table.Column<string>(type: "TEXT", nullable: true),
                DirectedBy = table.Column<string>(type: "TEXT", nullable: true),
                AirDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                UsViewersInMillions = table.Column<double>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Episodes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Quotes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                Season = table.Column<int>(type: "INTEGER", nullable: true),
                Episode = table.Column<int>(type: "INTEGER", nullable: false),
                Text = table.Column<string>(type: "TEXT", nullable: true),
                Source = table.Column<string>(type: "TEXT", nullable: true),
                Narrator = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Quotes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Seasons",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                SeasonNumber = table.Column<int>(type: "INTEGER", nullable: false),
                NumberOfEpisodes = table.Column<int>(type: "INTEGER", nullable: true),
                DateFirstAired = table.Column<DateOnly>(type: "TEXT", nullable: true),
                DateLastAired = table.Column<DateOnly>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Seasons", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CharacterSeasons",
            columns: table => new
            {
                CharacterId = table.Column<Guid>(type: "TEXT", nullable: false),
                SeasonNumber = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterSeasons", x => new { x.CharacterId, x.SeasonNumber });
                table.ForeignKey(
                    name: "FK_CharacterSeasons_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EpisodeWriters",
            columns: table => new
            {
                EpisodeId = table.Column<Guid>(type: "TEXT", nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EpisodeWriters", x => new { x.EpisodeId, x.Order });
                table.ForeignKey(
                    name: "FK_EpisodeWriters_Episodes_EpisodeId",
                    column: x => x.EpisodeId,
                    principalTable: "Episodes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Characters_FirstName_LastName",
            table: "Characters",
            columns: new[] { "FirstName", "LastName" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Episodes_NumberInSeries",
            table: "Episodes",
            column: "NumberInSeries",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Quotes_Season_Episode",
            table: "Quotes",
            columns: new[] { "Season", "Episode" });

        migrationBuilder.CreateIndex(
            name: "IX_Seasons_SeasonNumber",
            table: "Seasons",
            column: "SeasonNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CharacterSeasons");

        migrationBuilder.DropTable(
            name: "EpisodeWriters");

        migrationBuilder.DropTable(
            name: "Quotes");

        migrationBuilder.DropTable(
            name: "Seasons");

        migrationBuilder.DropTable(
            name: "Characters");

        migrationBuilder.DropTable(
            name: "Episodes");
    }
}
