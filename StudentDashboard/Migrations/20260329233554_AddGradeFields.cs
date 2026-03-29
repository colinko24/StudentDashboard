using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddGradeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "Grade",
                table: "Assignments",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Grade",
                table: "Assessments",
                type: "REAL",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Assessments");
        }
    }
}
