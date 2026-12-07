using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_Market.Data.Migrations
{
    /// <inheritdoc />
    public partial class MotivRespingere : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotivRespingere",
                table: "Cereri",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotivRespingere",
                table: "Cereri");
        }
    }
}
