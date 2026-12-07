using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class ModificareStareAprobare2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CereriVanzator_AspNetUsers_UserId",
                table: "CereriVanzator");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CereriVanzator",
                table: "CereriVanzator");

            migrationBuilder.RenameTable(
                name: "CereriVanzator",
                newName: "Cereri");

            migrationBuilder.RenameIndex(
                name: "IX_CereriVanzator_UserId",
                table: "Cereri",
                newName: "IX_Cereri_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cereri",
                table: "Cereri",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cereri_AspNetUsers_UserId",
                table: "Cereri",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cereri_AspNetUsers_UserId",
                table: "Cereri");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cereri",
                table: "Cereri");

            migrationBuilder.RenameTable(
                name: "Cereri",
                newName: "CereriVanzator");

            migrationBuilder.RenameIndex(
                name: "IX_Cereri_UserId",
                table: "CereriVanzator",
                newName: "IX_CereriVanzator_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CereriVanzator",
                table: "CereriVanzator",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CereriVanzator_AspNetUsers_UserId",
                table: "CereriVanzator",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
