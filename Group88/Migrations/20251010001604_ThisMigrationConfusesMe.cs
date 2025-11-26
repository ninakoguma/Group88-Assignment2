using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Group88.Migrations
{
    /// <inheritdoc />
    public partial class ThisMigrationConfusesMe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Online sessions and talks.", "Webinar" },
                    { 2, "Live music and performances.", "Concert" },
                    { 3, "Hands-on learning events.", "Workshop" },
                    { 4, "Multi-speaker/track events.", "Conference" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "CategoryId", "Date", "Price", "Quantity", "Title" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 11, 5, 1, 0, 0, 0, DateTimeKind.Utc), 25.0m, 120, "Local Indie Concert" },
                    { 2, 2, new DateTime(2025, 11, 10, 1, 0, 0, 0, DateTimeKind.Utc), 250m, 50, "Sabrina Carpenter – Short n’ Sweet" },
                    { 3, 2, new DateTime(2025, 11, 21, 1, 0, 0, 0, DateTimeKind.Utc), 250m, 100, "KATSEYE — First Impact Tour" },
                    { 4, 1, new DateTime(2025, 10, 18, 18, 30, 0, 0, DateTimeKind.Utc), 0m, 200, "Intro to UX Webinar" },
                    { 5, 3, new DateTime(2025, 10, 22, 22, 0, 0, 0, DateTimeKind.Utc), 15.0m, 30, "Figma Basics Workshop" },
                    { 6, 4, new DateTime(2025, 12, 2, 14, 0, 0, 0, DateTimeKind.Utc), 199m, 400, "Tech Conf: Frontend 2025" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
