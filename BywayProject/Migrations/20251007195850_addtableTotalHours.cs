using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BywayProject.Migrations
{
    /// <inheritdoc />
    public partial class addtableTotalHours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalHours",
                table: "Courses",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalHours",
                table: "Courses");
        }
    }
}
