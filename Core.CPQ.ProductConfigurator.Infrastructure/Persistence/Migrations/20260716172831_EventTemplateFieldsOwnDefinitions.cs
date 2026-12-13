using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EventTemplateFieldsOwnDefinitions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "event_template_fields",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "event_template_fields",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "event_template_fields",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StorageType",
                table: "event_template_fields",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "event_template_fields",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "config",
                table: "event_template_fields",
                type: "jsonb",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE event_template_fields etf
                SET
                    "Key" = fd."Key",
                    "Name" = fd."Name",
                    "Description" = fd."Description",
                    "Type" = fd."Type",
                    "StorageType" = fd."StorageType",
                    "config" = fd."config"
                FROM field_definitions fd
                WHERE etf."FieldDefinitionId" = fd."Id";
                """);

            migrationBuilder.Sql("""
                UPDATE field_values fv
                SET "FieldId" = etf."Id"
                FROM events e, event_template_fields etf
                WHERE
                    fv."OwnerType" = 3
                    AND fv."OwnerId" = e."Id"
                    AND e."TemplateId" = etf."EventTemplateId"
                    AND fv."FieldId" = etf."FieldDefinitionId";
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                table: "event_template_fields",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "event_template_fields",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "config",
                table: "event_template_fields",
                type: "jsonb",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "jsonb",
                oldNullable: true);

            migrationBuilder.DropForeignKey(
                name: "FK_event_template_fields_field_definitions_FieldDefinitionId",
                table: "event_template_fields");

            migrationBuilder.DropIndex(
                name: "IX_event_template_fields_EventTemplateId_FieldDefinitionId",
                table: "event_template_fields");

            migrationBuilder.DropIndex(
                name: "IX_event_template_fields_FieldDefinitionId",
                table: "event_template_fields");

            migrationBuilder.DropColumn(
                name: "FieldDefinitionId",
                table: "event_template_fields");

            migrationBuilder.CreateIndex(
                name: "IX_event_template_fields_EventTemplateId_Key",
                table: "event_template_fields",
                columns: new[] { "EventTemplateId", "Key" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_event_template_fields_EventTemplateId_Key",
                table: "event_template_fields");

            migrationBuilder.AddColumn<Guid>(
                name: "FieldDefinitionId",
                table: "event_template_fields",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE event_template_fields etf
                SET "FieldDefinitionId" = fd."Id"
                FROM event_templates et, field_definitions fd
                WHERE
                    etf."EventTemplateId" = et."Id"
                    AND fd."CompanyId" = et."CompanyId"
                    AND fd."Key" = etf."Key";
                """);

            migrationBuilder.Sql("""
                UPDATE field_values fv
                SET "FieldId" = etf."FieldDefinitionId"
                FROM events e, event_template_fields etf
                WHERE
                    fv."OwnerType" = 3
                    AND fv."OwnerId" = e."Id"
                    AND e."TemplateId" = etf."EventTemplateId"
                    AND fv."FieldId" = etf."Id";
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "FieldDefinitionId",
                table: "event_template_fields",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "event_template_fields");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "event_template_fields");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "event_template_fields");

            migrationBuilder.DropColumn(
                name: "StorageType",
                table: "event_template_fields");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "event_template_fields");

            migrationBuilder.DropColumn(
                name: "config",
                table: "event_template_fields");

            migrationBuilder.CreateIndex(
                name: "IX_event_template_fields_EventTemplateId_FieldDefinitionId",
                table: "event_template_fields",
                columns: new[] { "EventTemplateId", "FieldDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_event_template_fields_FieldDefinitionId",
                table: "event_template_fields",
                column: "FieldDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_event_template_fields_field_definitions_FieldDefinitionId",
                table: "event_template_fields",
                column: "FieldDefinitionId",
                principalTable: "field_definitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
