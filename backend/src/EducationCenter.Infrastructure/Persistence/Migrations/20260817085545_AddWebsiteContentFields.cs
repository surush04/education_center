using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationCenter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWebsiteContentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BioJson",
                table: "Teachers",
                type: "TEXT",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExperienceJson",
                table: "Teachers",
                type: "TEXT",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Teachers",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowOnWebsite",
                table: "Teachers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WebsiteDisplayOrder",
                table: "Teachers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionJson",
                table: "LearningCenters",
                type: "TEXT",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MapUrl",
                table: "LearningCenters",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowOnWebsite",
                table: "LearningCenters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WebsiteDisplayOrder",
                table: "LearningCenters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WorkingHours",
                table: "LearningCenters",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicDescriptionJson",
                table: "Courses",
                type: "TEXT",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowOnWebsite",
                table: "Courses",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WebsiteDisplayOrder",
                table: "Courses",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WebsiteDurationJson",
                table: "Courses",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WebsiteScheduleJson",
                table: "Courses",
                type: "TEXT",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BioJson",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "ExperienceJson",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "ShowOnWebsite",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "WebsiteDisplayOrder",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "DescriptionJson",
                table: "LearningCenters");

            migrationBuilder.DropColumn(
                name: "MapUrl",
                table: "LearningCenters");

            migrationBuilder.DropColumn(
                name: "ShowOnWebsite",
                table: "LearningCenters");

            migrationBuilder.DropColumn(
                name: "WebsiteDisplayOrder",
                table: "LearningCenters");

            migrationBuilder.DropColumn(
                name: "WorkingHours",
                table: "LearningCenters");

            migrationBuilder.DropColumn(
                name: "PublicDescriptionJson",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "ShowOnWebsite",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "WebsiteDisplayOrder",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "WebsiteDurationJson",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "WebsiteScheduleJson",
                table: "Courses");
        }
    }
}
