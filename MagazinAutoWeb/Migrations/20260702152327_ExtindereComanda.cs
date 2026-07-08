using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MagazinAutoWeb.Migrations
{
    /// <inheritdoc />
    public partial class ExtindereComanda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdresaLivrare",
                table: "Comenzi",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NumeClient",
                table: "Comenzi",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Comenzi",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Comenzi",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Comenzi",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdresaLivrare",
                table: "Comenzi");

            migrationBuilder.DropColumn(
                name: "NumeClient",
                table: "Comenzi");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Comenzi");

            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Comenzi");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Comenzi");
        }
    }
}
