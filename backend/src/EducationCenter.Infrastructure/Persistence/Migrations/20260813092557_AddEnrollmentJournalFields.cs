using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationCenter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrollmentJournalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompletionPercent",
                table: "CourseEnrollments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "CourseEnrollments",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletionPercent",
                table: "CourseEnrollments");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "CourseEnrollments");
        }
    }
}
