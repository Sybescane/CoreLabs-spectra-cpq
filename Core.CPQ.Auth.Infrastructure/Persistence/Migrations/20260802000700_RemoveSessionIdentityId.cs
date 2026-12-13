using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Auth.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSessionIdentityId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_auth_sessions_IdentityId",
                table: "auth_sessions");

            migrationBuilder.DropColumn(
                name: "IdentityId",
                table: "auth_sessions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdentityId",
                table: "auth_sessions",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.Sql(
                """
                UPDATE auth_sessions
                SET "IdentityId" = "ExternalIdentityId"
                WHERE "ExternalIdentityId" IS NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_auth_sessions_IdentityId",
                table: "auth_sessions",
                column: "IdentityId");
        }
    }
}
