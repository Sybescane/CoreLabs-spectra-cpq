using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Auth.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountMembershipSessionContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AccountId",
                table: "auth_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Audience",
                table: "auth_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalIdentityId",
                table: "auth_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MembershipId",
                table: "auth_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE auth_sessions
                SET
                    "AccountId" = "UserId",
                    "ExternalIdentityId" = "IdentityId"
                WHERE "AccountId" IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_auth_sessions_AccountId",
                table: "auth_sessions",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_auth_sessions_AccountId_Audience",
                table: "auth_sessions",
                columns: new[] { "AccountId", "Audience" });

            migrationBuilder.CreateIndex(
                name: "IX_auth_sessions_ExternalIdentityId",
                table: "auth_sessions",
                column: "ExternalIdentityId");

            migrationBuilder.CreateIndex(
                name: "IX_auth_sessions_MembershipId",
                table: "auth_sessions",
                column: "MembershipId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_auth_sessions_AccountId",
                table: "auth_sessions");

            migrationBuilder.DropIndex(
                name: "IX_auth_sessions_AccountId_Audience",
                table: "auth_sessions");

            migrationBuilder.DropIndex(
                name: "IX_auth_sessions_ExternalIdentityId",
                table: "auth_sessions");

            migrationBuilder.DropIndex(
                name: "IX_auth_sessions_MembershipId",
                table: "auth_sessions");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "auth_sessions");

            migrationBuilder.DropColumn(
                name: "Audience",
                table: "auth_sessions");

            migrationBuilder.DropColumn(
                name: "ExternalIdentityId",
                table: "auth_sessions");

            migrationBuilder.DropColumn(
                name: "MembershipId",
                table: "auth_sessions");
        }
    }
}
