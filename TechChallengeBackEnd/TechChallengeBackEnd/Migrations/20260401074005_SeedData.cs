using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechChallengeBackEnd.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "IsoCode", "Name" },
                values: new object[,]
                {
                    { 1, "AT", "Austria" },
                    { 2, "DE", "Germany" },
                    { 3, "CH", "Switzerland" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "CountryId", "Name", "PostalCode" },
                values: new object[,]
                {
                    { 1, 1, "Vienna", "1010" },
                    { 2, 1, "St. Pölten", "3100" },
                    { 3, 1, "Linz", "4020" },
                    { 4, 2, "Munich", "80331" },
                    { 5, 2, "Berlin", "10115" },
                    { 6, 3, "Zurich", "8001" }
                });

            migrationBuilder.InsertData(
                table: "AddressEntries",
                columns: new[] { "Id", "CityId", "FirstName", "HouseNumber", "LastName", "Street" },
                values: new object[,]
                {
                    { 1, 1, "Max", "1", "Mustermann", "Hauptstraße" },
                    { 2, 1, "Anna", "12A", "Schmidt", "Ringstraße" },
                    { 3, 2, "Lukas", "5", "Gruber", "Bahnhofstraße" },
                    { 4, 3, "Julia", "88", "Müller", "Landstraße" },
                    { 5, 4, "David", "3", "Fischer", "Marienplatz" },
                    { 6, 5, "Sophie", "10", "Weber", "Alexanderplatz" },
                    { 7, 6, "Noah", "22", "Meier", "Bahnhofstrasse" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AddressEntries",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
