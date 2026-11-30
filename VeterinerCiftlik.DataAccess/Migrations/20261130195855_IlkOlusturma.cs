using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HayvanTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Kategori = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HayvanTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Padoklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Padoklar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rasyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rasyonlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SohbetMesajlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Gonderen = table.Column<int>(type: "int", nullable: false),
                    Mesaj = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SohbetMesajlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Yemler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Stok = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yemler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gruplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Amac = table.Column<int>(type: "int", nullable: false),
                    HayvanTuruId = table.Column<int>(type: "int", nullable: false),
                    PadokId = table.Column<int>(type: "int", nullable: true),
                    RasyonId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gruplar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gruplar_HayvanTurleri_HayvanTuruId",
                        column: x => x.HayvanTuruId,
                        principalTable: "HayvanTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gruplar_Padoklar_PadokId",
                        column: x => x.PadokId,
                        principalTable: "Padoklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gruplar_Rasyonlar_RasyonId",
                        column: x => x.RasyonId,
                        principalTable: "Rasyonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RasyonDetaylari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RasyonId = table.Column<int>(type: "int", nullable: false),
                    YemId = table.Column<int>(type: "int", nullable: false),
                    HayvanBasiGunlukKg = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RasyonDetaylari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RasyonDetaylari_Rasyonlar_RasyonId",
                        column: x => x.RasyonId,
                        principalTable: "Rasyonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RasyonDetaylari_Yemler_YemId",
                        column: x => x.YemId,
                        principalTable: "Yemler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hayvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KupeNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Irk = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Cinsiyet = table.Column<int>(type: "int", nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GirisKilosu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    HayvanTuruId = table.Column<int>(type: "int", nullable: false),
                    GrupId = table.Column<int>(type: "int", nullable: true),
                    AnneId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hayvanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hayvanlar_Gruplar_GrupId",
                        column: x => x.GrupId,
                        principalTable: "Gruplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hayvanlar_HayvanTurleri_HayvanTuruId",
                        column: x => x.HayvanTuruId,
                        principalTable: "HayvanTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hayvanlar_Hayvanlar_AnneId",
                        column: x => x.AnneId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "YemlemeKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GrupId = table.Column<int>(type: "int", nullable: false),
                    YemId = table.Column<int>(type: "int", nullable: false),
                    ToplamKg = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HayvanSayisi = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YemlemeKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YemlemeKayitlari_Gruplar_GrupId",
                        column: x => x.GrupId,
                        principalTable: "Gruplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_YemlemeKayitlari_Yemler_YemId",
                        column: x => x.YemId,
                        principalTable: "Yemler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AIRaporlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    HayvanId = table.Column<int>(type: "int", nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIRaporlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AIRaporlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    AsiAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonrakiAsiTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrupGecmisleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    GrupId = table.Column<int>(type: "int", nullable: false),
                    GirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CikisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupGecmisleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrupGecmisleri_Gruplar_GrupId",
                        column: x => x.GrupId,
                        principalTable: "Gruplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrupGecmisleri_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaglikKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    Belirti = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Teshis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tedavi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Not = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaglikKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaglikKayitlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SutKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    SabahLt = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AksamLt = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SutKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SutKayitlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tartimlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    Kilo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tartimlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tartimlar_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Uyarilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanId = table.Column<int>(type: "int", nullable: true),
                    PadokId = table.Column<int>(type: "int", nullable: true),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    OnemDerecesi = table.Column<int>(type: "int", nullable: false),
                    Mesaj = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AIYorumu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OkunduMu = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyarilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Uyarilar_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Uyarilar_Padoklar_PadokId",
                        column: x => x.PadokId,
                        principalTable: "Padoklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AIRaporlari_HayvanId",
                table: "AIRaporlari",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_HayvanId",
                table: "AsiKayitlari",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_GrupGecmisleri_GrupId",
                table: "GrupGecmisleri",
                column: "GrupId");

            migrationBuilder.CreateIndex(
                name: "IX_GrupGecmisleri_HayvanId",
                table: "GrupGecmisleri",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Gruplar_HayvanTuruId",
                table: "Gruplar",
                column: "HayvanTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Gruplar_PadokId",
                table: "Gruplar",
                column: "PadokId");

            migrationBuilder.CreateIndex(
                name: "IX_Gruplar_RasyonId",
                table: "Gruplar",
                column: "RasyonId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_AnneId",
                table: "Hayvanlar",
                column: "AnneId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_GrupId",
                table: "Hayvanlar",
                column: "GrupId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_HayvanTuruId",
                table: "Hayvanlar",
                column: "HayvanTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_KupeNo",
                table: "Hayvanlar",
                column: "KupeNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HayvanTurleri_Ad",
                table: "HayvanTurleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RasyonDetaylari_RasyonId",
                table: "RasyonDetaylari",
                column: "RasyonId");

            migrationBuilder.CreateIndex(
                name: "IX_RasyonDetaylari_YemId",
                table: "RasyonDetaylari",
                column: "YemId");

            migrationBuilder.CreateIndex(
                name: "IX_SaglikKayitlari_HayvanId",
                table: "SaglikKayitlari",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_SutKayitlari_HayvanId",
                table: "SutKayitlari",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Tartimlar_HayvanId",
                table: "Tartimlar",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Uyarilar_HayvanId",
                table: "Uyarilar",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Uyarilar_PadokId",
                table: "Uyarilar",
                column: "PadokId");

            migrationBuilder.CreateIndex(
                name: "IX_YemlemeKayitlari_GrupId",
                table: "YemlemeKayitlari",
                column: "GrupId");

            migrationBuilder.CreateIndex(
                name: "IX_YemlemeKayitlari_YemId",
                table: "YemlemeKayitlari",
                column: "YemId");

            migrationBuilder.CreateIndex(
                name: "IX_Yemler_Ad",
                table: "Yemler",
                column: "Ad",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIRaporlari");

            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "GrupGecmisleri");

            migrationBuilder.DropTable(
                name: "RasyonDetaylari");

            migrationBuilder.DropTable(
                name: "SaglikKayitlari");

            migrationBuilder.DropTable(
                name: "SohbetMesajlari");

            migrationBuilder.DropTable(
                name: "SutKayitlari");

            migrationBuilder.DropTable(
                name: "Tartimlar");

            migrationBuilder.DropTable(
                name: "Uyarilar");

            migrationBuilder.DropTable(
                name: "YemlemeKayitlari");

            migrationBuilder.DropTable(
                name: "Hayvanlar");

            migrationBuilder.DropTable(
                name: "Yemler");

            migrationBuilder.DropTable(
                name: "Gruplar");

            migrationBuilder.DropTable(
                name: "HayvanTurleri");

            migrationBuilder.DropTable(
                name: "Padoklar");

            migrationBuilder.DropTable(
                name: "Rasyonlar");
        }
    }
}
