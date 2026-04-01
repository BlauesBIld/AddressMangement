using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechChallengeBackEnd.Migrations
{
    /// <inheritdoc />
    public partial class SplitPersonFromAddressAndSelectableColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int?>(
                name: "PersonId",
                table: "AddressEntries",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                });

            migrationBuilder.Sql("""
                INSERT INTO "People" ("Id", "FirstName", "LastName")
                SELECT "Id", "FirstName", "LastName"
                FROM "AddressEntries";
                """);

            migrationBuilder.Sql("""
                UPDATE "AddressEntries"
                SET "PersonId" = "Id";
                """);

            migrationBuilder.Sql("""
                SELECT setval(
                    pg_get_serial_sequence('"People"', 'Id'),
                    COALESCE((SELECT MAX("Id") FROM "People"), 1),
                    true);
                """);

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "St. Polten");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 1,
                column: "Street",
                value: "Hauptstrasse");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 2,
                column: "Street",
                value: "Ringstrasse");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 3,
                column: "Street",
                value: "Bahnhofstrasse");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 4,
                column: "Street",
                value: "Landstrasse");

            migrationBuilder.UpdateData(
                table: "People",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastName",
                value: "Muller");

            migrationBuilder.AlterColumn<int>(
                name: "PersonId",
                table: "AddressEntries",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.DropIndex(
                name: "IX_AddressEntries_LastName",
                table: "AddressEntries");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AddressEntries");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AddressEntries");

            migrationBuilder.CreateIndex(
                name: "IX_AddressEntries_PersonId",
                table: "AddressEntries",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_People_LastName",
                table: "People",
                column: "LastName");

            migrationBuilder.AddForeignKey(
                name: "FK_AddressEntries_People_PersonId",
                table: "AddressEntries",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddressEntries_People_PersonId",
                table: "AddressEntries");

            migrationBuilder.DropIndex(
                name: "IX_AddressEntries_PersonId",
                table: "AddressEntries");

            migrationBuilder.DropColumn(
                name: "PersonId",
                table: "AddressEntries");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AddressEntries",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AddressEntries",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "AddressEntries" AS ae
                SET
                    "FirstName" = p."FirstName",
                    "LastName" = p."LastName"
                FROM "People" AS p
                WHERE ae."Id" = p."Id";
                """);

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 1,
                column: "Street",
                value: "Hauptstraße");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 2,
                column: "Street",
                value: "Ringstraße");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 3,
                column: "Street",
                value: "Bahnhofstraße");

            migrationBuilder.UpdateData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LastName", "Street" },
                values: new object[] { "Müller", "Landstraße" });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "St. Pölten");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.CreateIndex(
                name: "IX_AddressEntries_LastName",
                table: "AddressEntries",
                column: "LastName");
        }
    }
}
