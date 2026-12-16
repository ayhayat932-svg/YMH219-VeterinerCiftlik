using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Süt kaydı artık laktasyona bağlı ve tek "günlük verim" alanı var (sabah / akşam yerine).
    /// EF'in taslağı akşam sütünü silip yeni sütunu 0 ile dolduruyordu; mevcut kayıtlar bozulmasın diye elle yazıldı:
    ///  - Günlük verim = sabah + akşam.
    ///  - Süt kaydı olan her hayvana, ilk süt tarihinden başlayan ve devam eden "1. laktasyon" açılır;
    ///    o hayvanın tüm süt kayıtları bu laktasyona bağlanır.
    /// </summary>
    public partial class LaktasyonVeGunlukVerim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Laktasyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    No = table.Column<int>(type: "int", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bitis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KuruDonemGun = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laktasyonlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Laktasyonlar_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Laktasyonlar_HayvanId_No",
                table: "Laktasyonlar",
                columns: new[] { "HayvanId", "No" },
                unique: true);

            // Yeni sütunlar: önce boş olabilir şekilde eklenir, mevcut kayıtlar doldurulunca zorunlu yapılır.
            migrationBuilder.AddColumn<decimal>(
                name: "GunlukVerimLt",
                table: "SutKayitlari",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "LaktasyonId",
                table: "SutKayitlari",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("UPDATE SutKayitlari SET GunlukVerimLt = SabahLt + AksamLt;");

            migrationBuilder.Sql(@"
INSERT INTO Laktasyonlar (HayvanId, No, Baslangic, Bitis, KuruDonemGun, OlusturmaTarihi)
SELECT HayvanId, 1, MIN(CAST(Tarih AS date)), NULL, NULL, SYSDATETIME()
FROM SutKayitlari
GROUP BY HayvanId;");

            migrationBuilder.Sql(@"
UPDATE s SET s.LaktasyonId = l.Id
FROM SutKayitlari s
INNER JOIN Laktasyonlar l ON l.HayvanId = s.HayvanId;");

            migrationBuilder.AlterColumn<int>(
                name: "LaktasyonId",
                table: "SutKayitlari",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(name: "SabahLt", table: "SutKayitlari");
            migrationBuilder.DropColumn(name: "AksamLt", table: "SutKayitlari");

            migrationBuilder.CreateIndex(
                name: "IX_SutKayitlari_LaktasyonId",
                table: "SutKayitlari",
                column: "LaktasyonId");

            migrationBuilder.AddForeignKey(
                name: "FK_SutKayitlari_Laktasyonlar_LaktasyonId",
                table: "SutKayitlari",
                column: "LaktasyonId",
                principalTable: "Laktasyonlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>Geri alma: günlük verim sabah sütüne yazılır (akşam 0), laktasyonlar silinir.</summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SutKayitlari_Laktasyonlar_LaktasyonId",
                table: "SutKayitlari");

            migrationBuilder.DropIndex(
                name: "IX_SutKayitlari_LaktasyonId",
                table: "SutKayitlari");

            migrationBuilder.AddColumn<decimal>(
                name: "SabahLt",
                table: "SutKayitlari",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AksamLt",
                table: "SutKayitlari",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.Sql("UPDATE SutKayitlari SET SabahLt = GunlukVerimLt;");

            migrationBuilder.DropColumn(name: "LaktasyonId", table: "SutKayitlari");
            migrationBuilder.DropColumn(name: "GunlukVerimLt", table: "SutKayitlari");

            migrationBuilder.DropTable(name: "Laktasyonlar");
        }
    }
}