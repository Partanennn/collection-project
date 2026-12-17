using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Collection.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261217191307_AddCollectionOwnership : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Imdb",
            table: "Movies",
            type: "character varying(20)",
            maxLength: 20,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.Sql(
            """
            UPDATE "Books"
            SET "Isbn" = NULL
            WHERE "Isbn" IS NULL OR BTRIM("Isbn") = '';

            UPDATE "Books"
            SET "Isbn" = UPPER(REGEXP_REPLACE(BTRIM("Isbn"), '[^A-Za-z0-9]', '', 'g'))
            WHERE "Isbn" IS NOT NULL;

            UPDATE "Movies"
            SET "Imdb" = NULL
            WHERE "Imdb" IS NULL OR BTRIM("Imdb") = '';

            UPDATE "Movies"
            SET "Imdb" = UPPER(BTRIM("Imdb"))
            WHERE "Imdb" IS NOT NULL;

            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1
                    FROM "Books"
                    WHERE "Isbn" IS NOT NULL
                    GROUP BY "Isbn", "Format"
                    HAVING COUNT(*) > 1
                ) THEN
                    RAISE EXCEPTION 'Duplicate ISBN values exist for the same media format';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM "Movies"
                    WHERE "Imdb" IS NOT NULL
                    GROUP BY "Imdb", "Format"
                    HAVING COUNT(*) > 1
                ) THEN
                    RAISE EXCEPTION 'Duplicate IMDb values exist for the same media format';
                END IF;
            END $$;
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Isbn",
            table: "Books",
            type: "character varying(30)",
            maxLength: 30,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.CreateTable(
            name: "UserBooks",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false),
                BookId = table.Column<int>(type: "integer", nullable: false),
                PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserBooks", x => new { x.UserId, x.BookId });
                table.ForeignKey(
                    name: "FK_UserBooks_Books_BookId",
                    column: x => x.BookId,
                    principalTable: "Books",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserBooks_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserMovies",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false),
                MovieId = table.Column<int>(type: "integer", nullable: false),
                PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserMovies", x => new { x.UserId, x.MovieId });
                table.ForeignKey(
                    name: "FK_UserMovies_Movies_MovieId",
                    column: x => x.MovieId,
                    principalTable: "Movies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserMovies_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Movies_Imdb_Format",
            table: "Movies",
            columns: new[] { "Imdb", "Format" },
            unique: true,
            filter: "\"Imdb\" IS NOT NULL AND \"Imdb\" <> ''");

        migrationBuilder.CreateIndex(
            name: "IX_Books_Isbn_Format",
            table: "Books",
            columns: new[] { "Isbn", "Format" },
            unique: true,
            filter: "\"Isbn\" IS NOT NULL AND \"Isbn\" <> ''");

        migrationBuilder.CreateIndex(
            name: "IX_UserBooks_BookId",
            table: "UserBooks",
            column: "BookId");

        migrationBuilder.CreateIndex(
            name: "IX_UserMovies_MovieId",
            table: "UserMovies",
            column: "MovieId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UserBooks");

        migrationBuilder.DropTable(
            name: "UserMovies");

        migrationBuilder.DropIndex(
            name: "IX_Movies_Imdb_Format",
            table: "Movies");

        migrationBuilder.DropIndex(
            name: "IX_Books_Isbn_Format",
            table: "Books");

        migrationBuilder.AlterColumn<string>(
            name: "Imdb",
            table: "Movies",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(20)",
            oldMaxLength: 20,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Isbn",
            table: "Books",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(30)",
            oldMaxLength: 30,
            oldNullable: true);
    }
}
