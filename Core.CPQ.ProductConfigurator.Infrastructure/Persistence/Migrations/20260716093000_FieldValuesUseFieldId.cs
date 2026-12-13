using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ProductConfiguratorDbContext))]
[Migration("20260716093000_FieldValuesUseFieldId")]
public partial class FieldValuesUseFieldId : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "FieldDefinitionId",
            table: "field_values",
            newName: "FieldId");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_FieldDefinitionId_ValueDateTime",
            table: "field_values",
            newName: "IX_field_values_FieldId_ValueDateTime");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_FieldDefinitionId_ValueNumber",
            table: "field_values",
            newName: "IX_field_values_FieldId_ValueNumber");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_FieldDefinitionId_ValueString",
            table: "field_values",
            newName: "IX_field_values_FieldId_ValueString");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_OwnerType_OwnerId_FieldDefinitionId",
            table: "field_values",
            newName: "IX_field_values_OwnerType_OwnerId_FieldId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameIndex(
            name: "IX_field_values_OwnerType_OwnerId_FieldId",
            table: "field_values",
            newName: "IX_field_values_OwnerType_OwnerId_FieldDefinitionId");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_FieldId_ValueString",
            table: "field_values",
            newName: "IX_field_values_FieldDefinitionId_ValueString");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_FieldId_ValueNumber",
            table: "field_values",
            newName: "IX_field_values_FieldDefinitionId_ValueNumber");

        migrationBuilder.RenameIndex(
            name: "IX_field_values_FieldId_ValueDateTime",
            table: "field_values",
            newName: "IX_field_values_FieldDefinitionId_ValueDateTime");

        migrationBuilder.RenameColumn(
            name: "FieldId",
            table: "field_values",
            newName: "FieldDefinitionId");
    }
}
