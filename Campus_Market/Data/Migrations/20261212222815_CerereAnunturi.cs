using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class CerereAnunturi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CerereAnunt_Anunturi_AnuntId",
                table: "CerereAnunt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CerereAnunt",
                table: "CerereAnunt");

            migrationBuilder.RenameTable(
                name: "CerereAnunt",
                newName: "CereriAnunturi");

            migrationBuilder.RenameIndex(
                name: "IX_CerereAnunt_AnuntId",
                table: "CereriAnunturi",
                newName: "IX_CereriAnunturi_AnuntId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CereriAnunturi",
                table: "CereriAnunturi",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CereriAnunturi_Anunturi_AnuntId",
                table: "CereriAnunturi",
                column: "AnuntId",
                principalTable: "Anunturi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CereriAnunturi_Anunturi_AnuntId",
                table: "CereriAnunturi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CereriAnunturi",
                table: "CereriAnunturi");

            migrationBuilder.RenameTable(
                name: "CereriAnunturi",
                newName: "CerereAnunt");

            migrationBuilder.RenameIndex(
                name: "IX_CereriAnunturi_AnuntId",
                table: "CerereAnunt",
                newName: "IX_CerereAnunt_AnuntId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CerereAnunt",
                table: "CerereAnunt",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CerereAnunt_Anunturi_AnuntId",
                table: "CerereAnunt",
                column: "AnuntId",
                principalTable: "Anunturi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
