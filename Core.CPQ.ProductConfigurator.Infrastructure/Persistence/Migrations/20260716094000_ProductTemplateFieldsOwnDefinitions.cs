using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ProductConfiguratorDbContext))]
[Migration("20260716094000_ProductTemplateFieldsOwnDefinitions")]
public partial class ProductTemplateFieldsOwnDefinitions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_product_template_fields_field_definitions_FieldDefinitionEn~",
            table: "product_template_fields");

        migrationBuilder.DropForeignKey(
            name: "FK_product_template_fields_field_definitions_FieldDefinitionId",
            table: "product_template_fields");

        migrationBuilder.DropIndex(
            name: "IX_product_template_fields_FieldDefinitionEntityId",
            table: "product_template_fields");

        migrationBuilder.DropIndex(
            name: "IX_product_template_fields_FieldDefinitionId",
            table: "product_template_fields");

        migrationBuilder.DropIndex(
            name: "IX_product_template_fields_ProductTemplateId_FieldDefinitionId",
            table: "product_template_fields");

        migrationBuilder.AddColumn<string>(
            name: "Key",
            table: "product_template_fields",
            type: "character varying(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Name",
            table: "product_template_fields",
            type: "character varying(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "product_template_fields",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Type",
            table: "product_template_fields",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "StorageType",
            table: "product_template_fields",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "config",
            table: "product_template_fields",
            type: "jsonb",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE product_template_fields ptf
            SET
                "Key" = fd."Key",
                "Name" = fd."Name",
                "Description" = fd."Description",
                "Type" = fd."Type",
                "StorageType" = fd."StorageType",
                "config" = fd."config"
            FROM field_definitions fd
            WHERE ptf."FieldDefinitionId" = fd."Id";
            """);

        migrationBuilder.Sql("""
            UPDATE field_values fv
            SET "FieldId" = ptf."Id"
            FROM products p, product_template_fields ptf
            WHERE
                fv."OwnerType" = 2
                AND fv."OwnerId" = p."Id"
                AND p."ProductTemplateId" = ptf."ProductTemplateId"
                AND fv."FieldId" = ptf."FieldDefinitionId";
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Key",
            table: "product_template_fields",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "product_template_fields",
            type: "character varying(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(500)",
            oldMaxLength: 500,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "config",
            table: "product_template_fields",
            type: "jsonb",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "jsonb",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "FieldDefinitionEntityId",
            table: "product_template_fields");

        migrationBuilder.DropColumn(
            name: "FieldDefinitionId",
            table: "product_template_fields");

        migrationBuilder.CreateIndex(
            name: "IX_product_template_fields_ProductTemplateId_Key",
            table: "product_template_fields",
            columns: ["ProductTemplateId", "Key"],
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_product_template_fields_ProductTemplateId_Key",
            table: "product_template_fields");

        migrationBuilder.AddColumn<Guid>(
            name: "FieldDefinitionEntityId",
            table: "product_template_fields",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "FieldDefinitionId",
            table: "product_template_fields",
            type: "uuid",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE product_template_fields ptf
            SET "FieldDefinitionId" = fd."Id"
            FROM field_definitions fd
            WHERE fd."Key" = ptf."Key";
            """);

        migrationBuilder.Sql("""
            UPDATE field_values fv
            SET "FieldId" = ptf."FieldDefinitionId"
            FROM products p, product_template_fields ptf
            WHERE
                fv."OwnerType" = 2
                AND fv."OwnerId" = p."Id"
                AND p."ProductTemplateId" = ptf."ProductTemplateId"
                AND fv."FieldId" = ptf."Id";
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "FieldDefinitionId",
            table: "product_template_fields",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "Key",
            table: "product_template_fields");

        migrationBuilder.DropColumn(
            name: "Name",
            table: "product_template_fields");

        migrationBuilder.DropColumn(
            name: "Description",
            table: "product_template_fields");

        migrationBuilder.DropColumn(
            name: "Type",
            table: "product_template_fields");

        migrationBuilder.DropColumn(
            name: "StorageType",
            table: "product_template_fields");

        migrationBuilder.DropColumn(
            name: "config",
            table: "product_template_fields");

        migrationBuilder.CreateIndex(
            name: "IX_product_template_fields_FieldDefinitionEntityId",
            table: "product_template_fields",
            column: "FieldDefinitionEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_product_template_fields_FieldDefinitionId",
            table: "product_template_fields",
            column: "FieldDefinitionId");

        migrationBuilder.CreateIndex(
            name: "IX_product_template_fields_ProductTemplateId_FieldDefinitionId",
            table: "product_template_fields",
            columns: ["ProductTemplateId", "FieldDefinitionId"],
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_product_template_fields_field_definitions_FieldDefinitionEn~",
            table: "product_template_fields",
            column: "FieldDefinitionEntityId",
            principalTable: "field_definitions",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_product_template_fields_field_definitions_FieldDefinitionId",
            table: "product_template_fields",
            column: "FieldDefinitionId",
            principalTable: "field_definitions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
