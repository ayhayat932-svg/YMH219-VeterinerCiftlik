using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Ayarlar tablosu: veteriner şifresinin özeti (hash) burada tutulur; sağlık verileri veteriner kilidiyle korunur.
    /// </summary>
    public partial class VeterinerSifresi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ayarlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Anahtar = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Deger = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ayarlar", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ayarlar_Anahtar",
                table: "Ayarlar",
                column: "Anahtar",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ayarlar");
        }
    }
}
