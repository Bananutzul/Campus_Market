using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class CerereAnunt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CerereAnunt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MesajRespingere = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataCreare = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataRaspuns = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AnuntId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CerereAnunt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CerereAnunt_Anunturi_AnuntId",
                        column: x => x.AnuntId,
                        principalTable: "Anunturi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CerereAnunt_AnuntId",
                table: "CerereAnunt",
                column: "AnuntId",
                unique: true,
                filter: "[DataRaspuns] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CerereAnunt");
        }
    }
}
