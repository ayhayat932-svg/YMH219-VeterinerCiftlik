using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class BaslangicHayvanTurleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HayvanTurleri",
                columns: new[] { "Id", "Ad", "Kategori", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, "Sığır", 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Koyun", 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Keçi", 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HayvanTurleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "HayvanTurleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "HayvanTurleri",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
