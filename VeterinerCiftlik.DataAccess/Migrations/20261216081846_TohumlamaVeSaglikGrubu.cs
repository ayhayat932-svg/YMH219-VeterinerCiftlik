using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Büyükbaş için Tohumlamalar tablosu; sağlık kaydına olay anındaki grup (bilgi amaçlı, boş olabilir).
    /// </summary>
    public partial class TohumlamaVeSaglikGrubu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GrupId",
                table: "SaglikKayitlari",
                type: "int",
                nullable: true);
            // Eski sağlık kayıtlarına, o tarihte hayvanın bulunduğu grup grup geçmişinden yazılır
            // (o gün bir grupta değilse boş kalır).
            migrationBuilder.Sql(@"
UPDATE s SET s.GrupId = (
    SELECT TOP 1 g.GrupId FROM GrupGecmisleri g
    WHERE g.HayvanId = s.HayvanId
      AND CAST(g.GirisTarihi AS date) <= CAST(s.Tarih AS date)
      AND (g.CikisTarihi IS NULL OR CAST(g.CikisTarihi AS date) >= CAST(s.Tarih AS date))
    ORDER BY g.GirisTarihi DESC)
FROM SaglikKayitlari s;");

            migrationBuilder.CreateTable(
                name: "Tohumlamalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Yontem = table.Column<int>(type: "int", nullable: false),
                    BogaSperma = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Tohumlayan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GebelikKontrolTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GebelikSonucu = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tohumlamalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tohumlamalar_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaglikKayitlari_GrupId",
                table: "SaglikKayitlari",
                column: "GrupId");

            migrationBuilder.CreateIndex(
                name: "IX_Tohumlamalar_HayvanId",
                table: "Tohumlamalar",
                column: "HayvanId");

            migrationBuilder.AddForeignKey(
                name: "FK_SaglikKayitlari_Gruplar_GrupId",
                table: "SaglikKayitlari",
                column: "GrupId",
                principalTable: "Gruplar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaglikKayitlari_Gruplar_GrupId",
                table: "SaglikKayitlari");

            migrationBuilder.DropTable(
                name: "Tohumlamalar");

            migrationBuilder.DropIndex(
                name: "IX_SaglikKayitlari_GrupId",
                table: "SaglikKayitlari");

            migrationBuilder.DropColumn(
                name: "GrupId",
                table: "SaglikKayitlari");
        }
    }
}
