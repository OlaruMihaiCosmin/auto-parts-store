using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MagazinAutoWeb.Migrations
{
    /// <inheritdoc />
    public partial class PozaProdus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImaginePath",
                table: "Produse",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImaginePath",
                table: "Produse");
        }
    }
}
