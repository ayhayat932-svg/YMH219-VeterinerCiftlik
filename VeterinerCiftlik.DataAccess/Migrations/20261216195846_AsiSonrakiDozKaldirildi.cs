using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Aşı kaydından sonraki doz tarihi kaldırıldı (eski tarihler silinir); aşı gecikmesi uyarıları da silinir.
    /// </summary>
    public partial class AsiSonrakiDozKaldirildi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Aşı gecikmesi kuralı kaldırıldı; onun ürettiği eski uyarılar (Tur = 3) da silinir.
            migrationBuilder.Sql("DELETE FROM Uyarilar WHERE Tur = 3;");

            migrationBuilder.DropColumn(
                name: "SonrakiAsiTarihi",
                table: "AsiKayitlari");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SonrakiAsiTarihi",
                table: "AsiKayitlari",
                type: "datetime2",
                nullable: true);
        }
    }
}
