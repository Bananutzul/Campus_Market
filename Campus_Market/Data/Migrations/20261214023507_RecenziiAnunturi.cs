using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class RecenziiAnunturi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recenzii",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    scor = table.Column<int>(type: "int", nullable: false),
                    Comentariu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DataCreare = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnuntId = table.Column<int>(type: "int", nullable: false),
                    UtilizatorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RecenzieId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recenzii", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recenzii_Anunturi_AnuntId",
                        column: x => x.AnuntId,
                        principalTable: "Anunturi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Recenzii_AspNetUsers_UtilizatorId",
                        column: x => x.UtilizatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Recenzii_Recenzii_RecenzieId",
                        column: x => x.RecenzieId,
                        principalTable: "Recenzii",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Recenzii_AnuntId",
                table: "Recenzii",
                column: "AnuntId");

            migrationBuilder.CreateIndex(
                name: "IX_Recenzii_RecenzieId",
                table: "Recenzii",
                column: "RecenzieId");

            migrationBuilder.CreateIndex(
                name: "IX_Recenzii_UtilizatorId",
                table: "Recenzii",
                column: "UtilizatorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recenzii");
        }
    }
}
