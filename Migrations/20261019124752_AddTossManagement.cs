using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CricTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddTossManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Decision",
                table: "Matches",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TossWonBy",
                table: "Matches",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Decision",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "TossWonBy",
                table: "Matches");
        }
    }
}
