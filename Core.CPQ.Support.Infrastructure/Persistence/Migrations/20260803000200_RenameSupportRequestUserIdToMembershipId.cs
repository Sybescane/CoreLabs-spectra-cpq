using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Support.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameSupportRequestUserIdToMembershipId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_support_requests_UserId",
                table: "support_requests",
                newName: "IX_support_requests_MembershipId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "support_requests",
                newName: "MembershipId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_support_requests_MembershipId",
                table: "support_requests",
                newName: "IX_support_requests_UserId");

            migrationBuilder.RenameColumn(
                name: "MembershipId",
                table: "support_requests",
                newName: "UserId");
        }
    }
}
