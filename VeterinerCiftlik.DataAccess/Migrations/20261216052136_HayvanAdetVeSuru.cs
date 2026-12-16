using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Kanatlılar sürü olarak kaydedilir: Hayvanlar tablosuna Adet eklenir (mevcut her kayıt 1 hayvandır).
    /// KupeNo artık at adı ve sürü adını da tuttuğu için 30 karaktere çıkarıldı.
    /// </summary>
    public partial class HayvanAdetVeSuru : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "KupeNo",
                table: "Hayvanlar",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<int>(
                name: "Adet",
                table: "Hayvanlar",
                type: "int",
                nullable: false,
                defaultValue: 1); // Mevcut kayıtların hepsi tek hayvan.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Not: 20 karakterden uzun at / sürü adı varsa geri alma, önce o adlar kısaltılmadan çalışmaz.
            migrationBuilder.DropColumn(
                name: "Adet",
                table: "Hayvanlar");

            migrationBuilder.AlterColumn<string>(
                name: "KupeNo",
                table: "Hayvanlar",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);
        }
    }
}
