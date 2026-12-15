using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class MigrationMergePrezentare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recenzii_Recenzii_RecenzieId",
                table: "Recenzii");

            migrationBuilder.DropIndex(
                name: "IX_Recenzii_RecenzieId",
                table: "Recenzii");

            migrationBuilder.DropColumn(
                name: "RecenzieId",
                table: "Recenzii");

            migrationBuilder.RenameColumn(
                name: "scor",
                table: "Recenzii",
                newName: "Scor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Scor",
                table: "Recenzii",
                newName: "scor");

            migrationBuilder.AddColumn<int>(
                name: "RecenzieId",
                table: "Recenzii",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recenzii_RecenzieId",
                table: "Recenzii",
                column: "RecenzieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recenzii_Recenzii_RecenzieId",
                table: "Recenzii",
                column: "RecenzieId",
                principalTable: "Recenzii",
                principalColumn: "Id");
        }
    }
}
