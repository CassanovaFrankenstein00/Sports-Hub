using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sports_Hub.Migrations
{
    /// <inheritdoc />
    public partial class Fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "winPercentage",
                table: "Teams");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "winPercentage",
                table: "Teams",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
