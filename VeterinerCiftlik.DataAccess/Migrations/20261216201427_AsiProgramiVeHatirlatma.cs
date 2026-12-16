using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Aşı programı (tür + aşı + tekrar aralığı) ve yapay zekanın yazdığı aşı hatırlatmaları (çiftçi / veteriner).
    /// </summary>
    public partial class AsiProgramiVeHatirlatma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsiHatirlatmalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CiftciMesaji = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    VeterinerMesaji = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    YapayZekaYazdi = table.Column<bool>(type: "bit", nullable: false),
                    CiftciyeGonderildi = table.Column<bool>(type: "bit", nullable: false),
                    VeterinereGonderildi = table.Column<bool>(type: "bit", nullable: false),
                    EpostaDurumu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OkunduMu = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiHatirlatmalari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AsiProgramlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanTuruId = table.Column<int>(type: "int", nullable: false),
                    AsiAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TekrarGun = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiProgramlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsiProgramlari_HayvanTurleri_HayvanTuruId",
                        column: x => x.HayvanTuruId,
                        principalTable: "HayvanTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AsiHatirlatmaKalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AsiHatirlatmasiId = table.Column<int>(type: "int", nullable: false),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    AsiAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PlanlananTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiHatirlatmaKalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsiHatirlatmaKalemleri_AsiHatirlatmalari_AsiHatirlatmasiId",
                        column: x => x.AsiHatirlatmasiId,
                        principalTable: "AsiHatirlatmalari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsiHatirlatmaKalemleri_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsiHatirlatmaKalemleri_AsiHatirlatmasiId",
                table: "AsiHatirlatmaKalemleri",
                column: "AsiHatirlatmasiId");

            migrationBuilder.CreateIndex(
                name: "IX_AsiHatirlatmaKalemleri_HayvanId_AsiAdi_PlanlananTarih",
                table: "AsiHatirlatmaKalemleri",
                columns: new[] { "HayvanId", "AsiAdi", "PlanlananTarih" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsiProgramlari_HayvanTuruId_AsiAdi",
                table: "AsiProgramlari",
                columns: new[] { "HayvanTuruId", "AsiAdi" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiHatirlatmaKalemleri");

            migrationBuilder.DropTable(
                name: "AsiProgramlari");

            migrationBuilder.DropTable(
                name: "AsiHatirlatmalari");
        }
    }
}
