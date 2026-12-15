using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Yemler artık bir hayvan türüne değil hayvan kategorisine (Büyükbaş, Küçükbaş, Kanatlı, Tek Tırnaklı) bağlı.
    /// EF bunu "HayvanTuruId sütununun adı değişti" sandığı için elle yazıldı: tür numarası kategori numarası
    /// değildir, mevcut veri türün kategorisine çevrilir (tavuğa bağlı yem → Kanatlı).
    /// </summary>
    public partial class YemHayvanKategorisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Kategori",
                table: "Yemler",
                type: "int",
                nullable: true);

            // Türe bağlı yemler o türün kategorisini alır; türü boş olan ortak yemler boş kalır.
            migrationBuilder.Sql("""
                UPDATE y SET y.Kategori = t.Kategori
                FROM Yemler y INNER JOIN HayvanTurleri t ON t.Id = y.HayvanTuruId;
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HayvanTuruId",
                table: "Yemler",
                type: "int",
                nullable: true);

            // Geri alırken her kategori o kategorideki ilk türe bağlanır (ör. Kanatlı → Tavuk).
            migrationBuilder.Sql("""
                UPDATE y SET y.HayvanTuruId = (SELECT MIN(t.Id) FROM HayvanTurleri t WHERE t.Kategori = y.Kategori)
                FROM Yemler y WHERE y.Kategori IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "Kategori",
                table: "Yemler");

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
        }
    }
}