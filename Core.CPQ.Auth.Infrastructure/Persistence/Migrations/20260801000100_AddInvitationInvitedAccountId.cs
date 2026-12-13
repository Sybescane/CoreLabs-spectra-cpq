using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Auth.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInvitationInvitedAccountId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InvitedAccountId",
                table: "invitations",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE invitations i
                SET "InvitedAccountId" = a."Id"
                FROM accounts a
                WHERE i."InvitedAccountId" IS NULL
                  AND UPPER(TRIM(i."Email")) = a."NormalizedEmail";
                """);

            migrationBuilder.CreateIndex(
                name: "IX_invitations_InvitedAccountId",
                table: "invitations",
                column: "InvitedAccountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_invitations_InvitedAccountId",
                table: "invitations");

            migrationBuilder.DropColumn(
                name: "InvitedAccountId",
                table: "invitations");
        }
    }
}
