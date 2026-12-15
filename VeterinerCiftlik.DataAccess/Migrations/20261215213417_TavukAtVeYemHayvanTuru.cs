using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class TavukAtVeYemHayvanTuru : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HayvanTuruId",
                table: "Yemler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Yemler_HayvanTuruId",
                table: "Yemler",
                column: "HayvanTuruId");

            migrationBuilder.AddForeignKey(
                name: "FK_Yemler_HayvanTurleri_HayvanTuruId",
                table: "Yemler",
                column: "HayvanTuruId",
                principalTable: "HayvanTurleri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // ---- Başlangıç verisi: Tavuk ve At türleri, tavuk / at yemleri ----
            // Düz SQL ile "yoksa ekle": kullanıcı aynı isimde kaydı ekrandan eklemişse dokunulmaz, tekrar eklenmez.
            // Tavuk / At daha önce eklendiyse o zaman Kanatlı / Tek Tırnaklı kategorisi olmadığı için kategorileri düzeltilir.
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM HayvanTurleri WHERE Ad = N'Tavuk')
                    INSERT INTO HayvanTurleri (Ad, Kategori, OlusturmaTarihi) VALUES (N'Tavuk', 3, GETDATE());
                ELSE
                    UPDATE HayvanTurleri SET Kategori = 3 WHERE Ad = N'Tavuk';

                IF NOT EXISTS (SELECT 1 FROM HayvanTurleri WHERE Ad = N'At')
                    INSERT INTO HayvanTurleri (Ad, Kategori, OlusturmaTarihi) VALUES (N'At', 4, GETDATE());
                ELSE
                    UPDATE HayvanTurleri SET Kategori = 4 WHERE Ad = N'At';
                """);

            // Tur: 1 = Kaba, 2 = Kesif. HayvanTuruId NULL = tüm türlere verilebilen ortak yem.
            migrationBuilder.Sql("""
                DECLARE @tavuk int = (SELECT Id FROM HayvanTurleri WHERE Ad = N'Tavuk');
                DECLARE @at int = (SELECT Id FROM HayvanTurleri WHERE Ad = N'At');

                INSERT INTO Yemler (Ad, Tur, BirimFiyat, Stok, HayvanTuruId, OlusturmaTarihi)
                SELECT y.Ad, y.Tur, 0, 0, y.HayvanTuruId, GETDATE()
                FROM (VALUES
                    (N'Etlik Piliç Başlangıç Yemi', 2, @tavuk),
                    (N'Etlik Piliç Büyütme Yemi',   2, @tavuk),
                    (N'Etlik Piliç Bitirme Yemi',   2, @tavuk),
                    (N'Yumurta Tavuğu Yemi',        2, @tavuk),
                    (N'At Yemi (Pelet)',            2, @at),
                    (N'Mısır',                      2, NULL),
                    (N'Buğday',                     2, NULL),
                    (N'Yulaf',                      2, NULL),
                    (N'Kepek',                      2, NULL),
                    (N'Kuru Ot',                    1, NULL),
                    (N'Yonca',                      1, NULL)
                ) AS y(Ad, Tur, HayvanTuruId)
                WHERE NOT EXISTS (SELECT 1 FROM Yemler WHERE Yemler.Ad = y.Ad);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Bu migration'ın eklediği yemler ve türler, hiçbir kayıtta kullanılmıyorsa geri alınır.
            migrationBuilder.Sql("""
                DELETE FROM Yemler
                WHERE Ad IN (N'Etlik Piliç Başlangıç Yemi', N'Etlik Piliç Büyütme Yemi', N'Etlik Piliç Bitirme Yemi',
                             N'Yumurta Tavuğu Yemi', N'At Yemi (Pelet)', N'Mısır', N'Buğday', N'Yulaf', N'Kepek', N'Kuru Ot', N'Yonca')
                  AND Stok = 0
                  AND NOT EXISTS (SELECT 1 FROM RasyonDetaylari r WHERE r.YemId = Yemler.Id)
                  AND NOT EXISTS (SELECT 1 FROM YemlemeKayitlari k WHERE k.YemId = Yemler.Id);

                DELETE FROM HayvanTurleri
                WHERE Ad IN (N'Tavuk', N'At')
                  AND NOT EXISTS (SELECT 1 FROM Hayvanlar h WHERE h.HayvanTuruId = HayvanTurleri.Id)
                  AND NOT EXISTS (SELECT 1 FROM Gruplar g WHERE g.HayvanTuruId = HayvanTurleri.Id)
                  AND NOT EXISTS (SELECT 1 FROM Yemler y WHERE y.HayvanTuruId = HayvanTurleri.Id);
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_Yemler_HayvanTurleri_HayvanTuruId",
                table: "Yemler");

            migrationBuilder.DropIndex(
                name: "IX_Yemler_HayvanTuruId",
                table: "Yemler");

            migrationBuilder.DropColumn(
                name: "HayvanTuruId",
                table: "Yemler");
        }
    }
}
