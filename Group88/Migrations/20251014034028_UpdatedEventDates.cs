using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group88.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedEventDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 15,
                column: "Date",
                value: new DateTime(2026, 8, 15, 20, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 16,
                column: "Date",
                value: new DateTime(2026, 9, 22, 19, 30, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 28,
                column: "Date",
                value: new DateTime(2026, 9, 8, 10, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 29,
                column: "Date",
                value: new DateTime(2026, 9, 25, 8, 30, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 30,
                column: "Date",
                value: new DateTime(2026, 8, 28, 9, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 15,
                column: "Date",
                value: new DateTime(2025, 8, 15, 20, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 16,
                column: "Date",
                value: new DateTime(2025, 9, 22, 19, 30, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 28,
                column: "Date",
                value: new DateTime(2025, 9, 8, 10, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 29,
                column: "Date",
                value: new DateTime(2025, 9, 25, 8, 30, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 30,
                column: "Date",
                value: new DateTime(2025, 8, 28, 9, 0, 0, 0, DateTimeKind.Utc));
        }
    }
}
