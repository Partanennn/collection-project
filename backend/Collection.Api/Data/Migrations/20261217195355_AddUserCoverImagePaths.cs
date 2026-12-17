using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Collection.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261217195355_AddUserCoverImagePaths : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CoverImagePath",
            table: "UserMovies",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CoverImagePath",
            table: "UserBooks",
            type: "text",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CoverImagePath",
            table: "UserMovies");

        migrationBuilder.DropColumn(
            name: "CoverImagePath",
            table: "UserBooks");
    }
}
