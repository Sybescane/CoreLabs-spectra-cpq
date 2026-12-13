using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Auth.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemovePasswordResetCompanyScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_password_reset_attempts_CompanyId_AccountId",
                table: "password_reset_attempts");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "password_reset_attempts");

            migrationBuilder.CreateIndex(
                name: "IX_password_reset_attempts_AccountId",
                table: "password_reset_attempts",
                column: "AccountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_password_reset_attempts_AccountId",
                table: "password_reset_attempts");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                table: "password_reset_attempts",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_password_reset_attempts_CompanyId_AccountId",
                table: "password_reset_attempts",
                columns: new[] { "CompanyId", "AccountId" });
        }
    }
}
