using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Auth.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenamePasswordResetUserIdToAccountId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_password_reset_attempts_CompanyId_UserId",
                table: "password_reset_attempts");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "password_reset_attempts",
                newName: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_password_reset_attempts_CompanyId_AccountId",
                table: "password_reset_attempts",
                columns: new[] { "CompanyId", "AccountId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_password_reset_attempts_CompanyId_AccountId",
                table: "password_reset_attempts");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                table: "password_reset_attempts",
                newName: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_password_reset_attempts_CompanyId_UserId",
                table: "password_reset_attempts",
                columns: new[] { "CompanyId", "UserId" });
        }
    }
}
