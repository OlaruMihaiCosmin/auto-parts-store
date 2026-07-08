using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MagazinAutoWeb.Migrations
{
    /// <inheritdoc />
    public partial class ActualizareTabelProduse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FurnizorId",
                table: "Produse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Produse_FurnizorId",
                table: "Produse",
                column: "FurnizorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produse_Furnizori_FurnizorId",
                table: "Produse",
                column: "FurnizorId",
                principalTable: "Furnizori",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produse_Furnizori_FurnizorId",
                table: "Produse");

            migrationBuilder.DropIndex(
                name: "IX_Produse_FurnizorId",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "FurnizorId",
                table: "Produse");
        }
    }
}
