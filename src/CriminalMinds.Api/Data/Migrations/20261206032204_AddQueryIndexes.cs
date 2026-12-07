using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CriminalMinds.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206032204_AddQueryIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Episodes_Season_SortOrder",
            table: "Episodes",
            columns: new[] { "Season", "SortOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_CharacterSeasons_SeasonNumber_CharacterId",
            table: "CharacterSeasons",
            columns: new[] { "SeasonNumber", "CharacterId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Episodes_Season_SortOrder",
            table: "Episodes");

        migrationBuilder.DropIndex(
            name: "IX_CharacterSeasons_SeasonNumber_CharacterId",
            table: "CharacterSeasons");
    }
}
