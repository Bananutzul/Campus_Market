using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class CategoriiDescriere : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descriere",
                table: "Categorii",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Categorii",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descriere",
                value: "Descriere Manuale");

            migrationBuilder.UpdateData(
                table: "Categorii",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descriere",
                value: "Descriere Electronice");

            migrationBuilder.UpdateData(
                table: "Categorii",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descriere",
                value: "Descriere Mobilier Camin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descriere",
                table: "Categorii");
        }
    }
}
