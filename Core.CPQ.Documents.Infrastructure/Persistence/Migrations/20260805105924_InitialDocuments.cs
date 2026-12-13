using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Documents.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "document_templates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PublishedVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    DraftVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "document_template_versions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    HtmlContent = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PublishedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ConcurrencyToken = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferencedVariables = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_template_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_document_template_versions_document_templates_DocumentTempl~",
                        column: x => x.DocumentTemplateId,
                        principalTable: "document_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_document_template_versions_DocumentTemplateId",
                table: "document_template_versions",
                column: "DocumentTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_document_template_versions_DocumentTemplateId_Number",
                table: "document_template_versions",
                columns: new[] { "DocumentTemplateId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_document_template_versions_DocumentTemplateId_Status",
                table: "document_template_versions",
                columns: new[] { "DocumentTemplateId", "Status" },
                unique: true,
                filter: "\"Status\" = 'Draft'");

            migrationBuilder.CreateIndex(
                name: "IX_document_templates_CompanyId",
                table: "document_templates",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_document_templates_CompanyId_Name",
                table: "document_templates",
                columns: new[] { "CompanyId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_document_templates_DraftVersionId",
                table: "document_templates",
                column: "DraftVersionId",
                unique: true,
                filter: "\"DraftVersionId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_document_templates_PublishedVersionId",
                table: "document_templates",
                column: "PublishedVersionId",
                unique: true,
                filter: "\"PublishedVersionId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "document_template_versions");

            migrationBuilder.DropTable(
                name: "document_templates");
        }
    }
}
