using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ProductConfiguratorDbContext))]
[Migration("20260716090000_OrderFormFieldsOwnDefinitions")]
public partial class OrderFormFieldsOwnDefinitions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_field_values_field_definitions_FieldDefinitionId",
            table: "field_values");

        migrationBuilder.DropForeignKey(
            name: "FK_order_form_fields_field_definitions_FieldDefinitionId",
            table: "order_form_fields");

        migrationBuilder.DropIndex(
            name: "IX_order_form_fields_FieldDefinitionId",
            table: "order_form_fields");

        migrationBuilder.DropIndex(
            name: "IX_order_form_fields_FormId_FieldDefinitionId",
            table: "order_form_fields");

        migrationBuilder.AddColumn<string>(
            name: "Key",
            table: "order_form_fields",
            type: "character varying(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Name",
            table: "order_form_fields",
            type: "character varying(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "order_form_fields",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsRequired",
            table: "order_form_fields",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<int>(
            name: "Type",
            table: "order_form_fields",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "StorageType",
            table: "order_form_fields",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "config",
            table: "order_form_fields",
            type: "jsonb",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE order_form_fields off
            SET
                "Key" = fd."Key",
                "Name" = fd."Name",
                "Description" = fd."Description",
                "IsRequired" = fd."IsRequired",
                "Type" = fd."Type",
                "StorageType" = fd."StorageType",
                "config" = fd."config"
            FROM field_definitions fd
            WHERE off."FieldDefinitionId" = fd."Id";
            """);

        migrationBuilder.Sql("""
            UPDATE field_values fv
            SET "FieldDefinitionId" = off."Id"
            FROM order_form_fields off
            WHERE
                fv."OwnerType" = 1
                AND fv."FieldDefinitionId" = off."FieldDefinitionId"
                AND (fv."FormId" IS NULL OR fv."FormId" = off."FormId");
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Key",
            table: "order_form_fields",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "order_form_fields",
            type: "character varying(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(500)",
            oldMaxLength: 500,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "config",
            table: "order_form_fields",
            type: "jsonb",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "jsonb",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "FieldDefinitionId",
            table: "order_form_fields");

        migrationBuilder.CreateIndex(
            name: "IX_order_form_fields_FormId_Key",
            table: "order_form_fields",
            columns: ["FormId", "Key"],
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_order_form_fields_FormId_Key",
            table: "order_form_fields");

        migrationBuilder.AddColumn<Guid>(
            name: "FieldDefinitionId",
            table: "order_form_fields",
            type: "uuid",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE order_form_fields off
            SET "FieldDefinitionId" = fd."Id"
            FROM field_definitions fd
            WHERE fd."Key" = off."Key";
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "FieldDefinitionId",
            table: "order_form_fields",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "Key",
            table: "order_form_fields");

        migrationBuilder.DropColumn(
            name: "Name",
            table: "order_form_fields");

        migrationBuilder.DropColumn(
            name: "Description",
            table: "order_form_fields");

        migrationBuilder.DropColumn(
            name: "IsRequired",
            table: "order_form_fields");

        migrationBuilder.DropColumn(
            name: "Type",
            table: "order_form_fields");

        migrationBuilder.DropColumn(
            name: "StorageType",
            table: "order_form_fields");

        migrationBuilder.DropColumn(
            name: "config",
            table: "order_form_fields");

        migrationBuilder.CreateIndex(
            name: "IX_order_form_fields_FieldDefinitionId",
            table: "order_form_fields",
            column: "FieldDefinitionId");

        migrationBuilder.CreateIndex(
            name: "IX_order_form_fields_FormId_FieldDefinitionId",
            table: "order_form_fields",
            columns: ["FormId", "FieldDefinitionId"],
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_order_form_fields_field_definitions_FieldDefinitionId",
            table: "order_form_fields",
            column: "FieldDefinitionId",
            principalTable: "field_definitions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_field_values_field_definitions_FieldDefinitionId",
            table: "field_values",
            column: "FieldDefinitionId",
            principalTable: "field_definitions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
