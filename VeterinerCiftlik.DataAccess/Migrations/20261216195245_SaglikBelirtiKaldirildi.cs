using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerCiftlik.DataAccess.Migrations
{
    /// <summary>
    /// Sağlık kaydından Belirti sütunu kaldırıldı (içindeki yazılar silinir); Teşhis zorunlu oldu.
    /// </summary>
    public partial class SaglikBelirtiKaldirildi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Belirti",
                table: "SaglikKayitlari");

            // Teşhis artık zorunlu: teşhisi girilmemiş eski kayıtlara "Belirtilmedi" yazılır.
            migrationBuilder.Sql("UPDATE SaglikKayitlari SET Teshis = N'Belirtilmedi' WHERE Teshis IS NULL OR LTRIM(RTRIM(Teshis)) = N'';");
            migrationBuilder.AlterColumn<string>(
                name: "Teshis",
                table: "SaglikKayitlari",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Teshis",
                table: "SaglikKayitlari",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<string>(
                name: "Belirti",
                table: "SaglikKayitlari",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }
    }
}
