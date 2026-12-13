using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Auth.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DropLegacyIdentityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auth_identities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "auth_identities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    Fio = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsSuperAdmin = table.Column<bool>(type: "boolean", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_identities", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_auth_identities_CompanyId",
                table: "auth_identities",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_auth_identities_Email",
                table: "auth_identities",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_auth_identities_UserId",
                table: "auth_identities",
                column: "UserId",
                unique: true);
        }
    }
}
