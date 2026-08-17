using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationCenter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanManagePayments",
                table: "UserAccounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE UserAccounts SET CanManagePayments = 1 WHERE Role = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanManagePayments",
                table: "UserAccounts");
        }
    }
}
