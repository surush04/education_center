using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationCenter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiTenantLearningCenters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserAccounts_Username",
                table: "UserAccounts");

            migrationBuilder.AddColumn<Guid>(
                name: "CenterId",
                table: "UserAccounts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CenterId",
                table: "Teachers",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CenterId",
                table: "Students",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CenterId",
                table: "CustomerLeads",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CenterId",
                table: "Courses",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "LearningCenters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LearningCenters", x => x.Id);
                });

            var defaultCenterId = "11111111-1111-1111-1111-111111111111";
            var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fffffff");

            migrationBuilder.Sql($"""
                INSERT INTO LearningCenters (Id, Name, Address, Phone, Email, IsActive, CreatedAt)
                VALUES ('{defaultCenterId}', 'British School Dushanbe', 'Dushanbe, Tajikistan', '+992 90 000 00 00', 'info@britishschool.tj', 1, '{now}');
                UPDATE Students SET CenterId = '{defaultCenterId}' WHERE CenterId = '00000000-0000-0000-0000-000000000000';
                UPDATE Teachers SET CenterId = '{defaultCenterId}' WHERE CenterId = '00000000-0000-0000-0000-000000000000';
                UPDATE Courses SET CenterId = '{defaultCenterId}' WHERE CenterId = '00000000-0000-0000-0000-000000000000';
                UPDATE CustomerLeads SET CenterId = '{defaultCenterId}' WHERE CenterId = '00000000-0000-0000-0000-000000000000';
                UPDATE UserAccounts SET Role = 2 WHERE Role = 1;
                UPDATE UserAccounts SET Role = 1 WHERE Role = 0;
                UPDATE UserAccounts SET CenterId = '{defaultCenterId}' WHERE CenterId IS NULL AND Role IN (1, 2);
                """);

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_CenterId_Username",
                table: "UserAccounts",
                columns: new[] { "CenterId", "Username" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_CenterId",
                table: "Teachers",
                column: "CenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_CenterId",
                table: "Students",
                column: "CenterId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerLeads_CenterId",
                table: "CustomerLeads",
                column: "CenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CenterId",
                table: "Courses",
                column: "CenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_LearningCenters_CenterId",
                table: "Courses",
                column: "CenterId",
                principalTable: "LearningCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerLeads_LearningCenters_CenterId",
                table: "CustomerLeads",
                column: "CenterId",
                principalTable: "LearningCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_LearningCenters_CenterId",
                table: "Students",
                column: "CenterId",
                principalTable: "LearningCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LearningCenters_CenterId",
                table: "Teachers",
                column: "CenterId",
                principalTable: "LearningCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAccounts_LearningCenters_CenterId",
                table: "UserAccounts",
                column: "CenterId",
                principalTable: "LearningCenters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_LearningCenters_CenterId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerLeads_LearningCenters_CenterId",
                table: "CustomerLeads");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_LearningCenters_CenterId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LearningCenters_CenterId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAccounts_LearningCenters_CenterId",
                table: "UserAccounts");

            migrationBuilder.DropTable(
                name: "LearningCenters");

            migrationBuilder.DropIndex(
                name: "IX_UserAccounts_CenterId_Username",
                table: "UserAccounts");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_CenterId",
                table: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_Students_CenterId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_CustomerLeads_CenterId",
                table: "CustomerLeads");

            migrationBuilder.DropIndex(
                name: "IX_Courses_CenterId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "CenterId",
                table: "UserAccounts");

            migrationBuilder.DropColumn(
                name: "CenterId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "CenterId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CenterId",
                table: "CustomerLeads");

            migrationBuilder.DropColumn(
                name: "CenterId",
                table: "Courses");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_Username",
                table: "UserAccounts",
                column: "Username",
                unique: true);
        }
    }
}
