using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationCenter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrollmentIsNewStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsNewStudent",
                table: "CourseEnrollments",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("""
                UPDATE CourseEnrollments SET IsNewStudent = 1
                WHERE Id IN (
                    SELECT e.Id FROM CourseEnrollments e
                    INNER JOIN (
                        SELECT StudentId, MIN(StartDate) AS MinStart
                        FROM CourseEnrollments
                        GROUP BY StudentId
                    ) first ON e.StudentId = first.StudentId AND e.StartDate = first.MinStart
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsNewStudent",
                table: "CourseEnrollments");
        }
    }
}
