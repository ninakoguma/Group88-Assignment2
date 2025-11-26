using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Group88.Migrations
{
    /// <inheritdoc />
    public partial class MoreSeedEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "CategoryId", "Date", "Price", "Quantity", "Title" },
                values: new object[,]
                {
                    { 7, 2, new DateTime(2026, 3, 6, 21, 30, 0, 0, DateTimeKind.Utc), 550m, 0, "TWICE - This Is For" },
                    { 8, 3, new DateTime(2025, 12, 14, 13, 0, 0, 0, DateTimeKind.Utc), 0m, 7, "Academy for Lifelong Learning Toronto" },
                    { 9, 1, new DateTime(2025, 11, 15, 19, 0, 0, 0, DateTimeKind.Utc), 0m, 150, "AI for Beginners Webinar" },
                    { 10, 1, new DateTime(2025, 11, 22, 20, 0, 0, 0, DateTimeKind.Utc), 0m, 0, "Digital Marketing Trends 2025" },
                    { 13, 3, new DateTime(2025, 11, 8, 18, 0, 0, 0, DateTimeKind.Utc), 49.99m, 25, "Python Crash Course" },
                    { 14, 3, new DateTime(2025, 11, 25, 17, 30, 0, 0, DateTimeKind.Utc), 89.0m, 0, "Photography Masterclass" },
                    { 15, 2, new DateTime(2025, 8, 15, 20, 0, 0, 0, DateTimeKind.Utc), 199.0m, 5, "The Weeknd - After Hours Tour" },
                    { 16, 2, new DateTime(2025, 9, 22, 19, 30, 0, 0, DateTimeKind.Utc), 275.0m, 0, "Drake - It's All A Blur Tour" },
                    { 17, 2, new DateTime(2025, 10, 18, 20, 0, 0, 0, DateTimeKind.Utc), 89.0m, 45, "Shawn Mendes - Wonder World Tour" },
                    { 18, 2, new DateTime(2025, 11, 28, 21, 0, 0, 0, DateTimeKind.Utc), 125.0m, 12, "Tyler, The Creator - CALL ME IF YOU GET LOST" },
                    { 19, 2, new DateTime(2026, 3, 15, 19, 0, 0, 0, DateTimeKind.Utc), 110.0m, 80, "Arctic Monkeys - The Car Tour" },
                    { 20, 2, new DateTime(2026, 4, 5, 20, 30, 0, 0, DateTimeKind.Utc), 185.0m, 3, "SZA - SOS Tour" },
                    { 21, 3, new DateTime(2025, 11, 12, 18, 30, 0, 0, DateTimeKind.Utc), 75.0m, 8, "TIFF Film Editing Workshop" },
                    { 22, 3, new DateTime(2025, 12, 3, 14, 0, 0, 0, DateTimeKind.Utc), 45.0m, 0, "AGO Watercolor Techniques" },
                    { 23, 3, new DateTime(2026, 1, 20, 10, 0, 0, 0, DateTimeKind.Utc), 65.0m, 25, "ROM Archaeology Dig Simulation" },
                    { 24, 3, new DateTime(2025, 11, 25, 16, 0, 0, 0, DateTimeKind.Utc), 0m, 2, "Coding for Kids @ Toronto Library" },
                    { 25, 3, new DateTime(2026, 2, 14, 17, 0, 0, 0, DateTimeKind.Utc), 120.0m, 15, "CN Tower Photography Masterclass" },
                    { 26, 3, new DateTime(2025, 12, 10, 11, 0, 0, 0, DateTimeKind.Utc), 85.0m, 0, "Kensington Market Food Tour Workshop" },
                    { 28, 4, new DateTime(2025, 9, 8, 10, 0, 0, 0, DateTimeKind.Utc), 349.0m, 0, "Toronto International Film Festival Industry Conference" },
                    { 29, 4, new DateTime(2025, 9, 25, 8, 30, 0, 0, DateTimeKind.Utc), 299.0m, 3, "Elevate Tech Festival" },
                    { 30, 4, new DateTime(2025, 8, 28, 9, 0, 0, 0, DateTimeKind.Utc), 199.0m, 50, "FAN EXPO Canada Professional Track" },
                    { 31, 4, new DateTime(2026, 1, 15, 8, 0, 0, 0, DateTimeKind.Utc), 450.0m, 75, "Toronto Real Estate Forum" },
                    { 32, 4, new DateTime(2025, 11, 30, 9, 30, 0, 0, DateTimeKind.Utc), 399.0m, 0, "Digital Finance Summit Toronto" },
                    { 33, 1, new DateTime(2025, 11, 5, 19, 0, 0, 0, DateTimeKind.Utc), 0m, 300, "Remote Work Strategies for Canadians" },
                    { 34, 1, new DateTime(2025, 11, 28, 18, 30, 0, 0, DateTimeKind.Utc), 0m, 0, "TFSA vs RRSP: Financial Planning" },
                    { 35, 1, new DateTime(2026, 1, 12, 20, 0, 0, 0, DateTimeKind.Utc), 0m, 150, "Canadian Immigration Updates 2025" },
                    { 36, 1, new DateTime(2025, 12, 9, 19, 30, 0, 0, DateTimeKind.Utc), 0m, 2, "First-Time Home Buyer Guide" },
                    { 37, 1, new DateTime(2026, 2, 18, 17, 0, 0, 0, DateTimeKind.Utc), 0m, 0, "AI Tools for Small Businesses" },
                    { 38, 1, new DateTime(2025, 12, 3, 18, 0, 0, 0, DateTimeKind.Utc), 0m, 80, "Climate Action: Canada's Roadmap" },
                    { 39, 4, new DateTime(2026, 3, 22, 8, 30, 0, 0, DateTimeKind.Utc), 375.0m, 120, "Toronto Health Innovation Summit" },
                    { 40, 4, new DateTime(2025, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 275.0m, 8, "Canadian Startup & VC Conference" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 40);
        }
    }
}
