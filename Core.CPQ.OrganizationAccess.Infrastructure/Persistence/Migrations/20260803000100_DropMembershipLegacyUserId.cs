using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DropMembershipLegacyUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_memberships_LegacyUserId",
                table: "memberships");

            migrationBuilder.DropColumn(
                name: "LegacyUserId",
                table: "memberships");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LegacyUserId",
                table: "memberships",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_memberships_LegacyUserId",
                table: "memberships",
                column: "LegacyUserId",
                unique: true);
        }
    }
}
