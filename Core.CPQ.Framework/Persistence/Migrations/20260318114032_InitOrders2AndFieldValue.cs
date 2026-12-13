using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Framework.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitOrders2AndFieldValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "field_values",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerType = table.Column<int>(type: "integer", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    FormId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FieldId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ValueString = table.Column<string>(type: "text", nullable: true),
                    ValueNumber = table.Column<double>(type: "double precision", nullable: true),
                    ValueBool = table.Column<bool>(type: "boolean", nullable: true),
                    ValueDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ValueGuid = table.Column<Guid>(type: "uuid", nullable: true),
                    ValueJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_field_values", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TemplateId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CurrentStatusId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<string>(type: "text", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<string>(type: "text", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_orders_order_statuses_CurrentStatusId",
                        column: x => x.CurrentStatusId,
                        principalTable: "order_statuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_CompanyId",
                table: "field_values",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_field_values_CompanyId_OwnerType_OwnerId",
                table: "field_values",
                columns: new[] { "CompanyId", "OwnerType", "OwnerId" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_FieldId_ValueDateTime",
                table: "field_values",
                columns: new[] { "FieldId", "ValueDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_FieldId_ValueNumber",
                table: "field_values",
                columns: new[] { "FieldId", "ValueNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_FieldId_ValueString",
                table: "field_values",
                columns: new[] { "FieldId", "ValueString" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_OwnerType_OwnerId_FieldId",
                table: "field_values",
                columns: new[] { "OwnerType", "OwnerId", "FieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_orders_CompanyId",
                table: "orders",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_orders_CurrentStatusId",
                table: "orders",
                column: "CurrentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_orders_TemplateId",
                table: "orders",
                column: "TemplateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "field_values");

            migrationBuilder.DropTable(
                name: "orders");
        }
    }
}
