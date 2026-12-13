using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Framework.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplatesAndOtherTheirEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_field_values_FieldId_ValueDateTime",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "IX_field_values_FieldId_ValueNumber",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "IX_field_values_FieldId_ValueString",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "IX_field_values_OwnerType_OwnerId_FieldId",
                table: "field_values");

            migrationBuilder.DropColumn(
                name: "ProductTemplateName",
                table: "products");

            migrationBuilder.DropColumn(
                name: "FieldId",
                table: "field_values");
            
            migrationBuilder.DropColumn(
                name: "ProductTemplateId",
                table: "products");
            
            migrationBuilder.AddColumn<Guid>(
                name: "ProductTemplateId",
                table: "products",
                type: "uuid",
                nullable: false);
            
            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "orders");
            
            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId",
                table: "orders",
                type: "uuid",
                nullable: false);
            
            migrationBuilder.DropColumn(
                name: "OrderTemplateId",
                table: "order_statuses");
            
            migrationBuilder.AddColumn<Guid>(
                name: "OrderTemplateId",
                table: "order_statuses",
                type: "uuid",
                nullable: false);
            
            migrationBuilder.AddColumn<Guid>(
                name: "OrderStatusId",
                table: "order_status_transitions",
                type: "uuid",
                nullable: true);

            migrationBuilder.DropColumn(
                name: "FormId",
                table: "field_values");
            
            migrationBuilder.AddColumn<Guid>(
                name: "FormId",
                table: "field_values",
                type: "uuid",
                nullable: false);

            migrationBuilder.AddColumn<Guid>(
                name: "FieldDefinitionId",
                table: "field_values",
                type: "uuid",
                maxLength: 100,
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "field_definitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                    LogicalType = table.Column<int>(type: "integer", nullable: false),
                    StorageType = table.Column<int>(type: "integer", nullable: false),
                    Config = table.Column<string>(type: "jsonb", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_field_definitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "order_templates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<string>(type: "text", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<string>(type: "text", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "product_templates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    base_price = table.Column<double>(type: "double precision", nullable: false),
                    unit_price_formula = table.Column<string>(type: "text", nullable: true),
                    pricing_mode = table.Column<int>(type: "integer", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_templates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_templates_product_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "product_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_forms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_forms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_order_forms_order_templates_OrderTemplateId",
                        column: x => x.OrderTemplateId,
                        principalTable: "order_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_dependency_rules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuantityFormula = table.Column<string>(type: "text", nullable: false),
                    ConditionFormula = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_dependency_rules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_dependency_rules_product_templates_ProductTemplateId",
                        column: x => x.ProductTemplateId,
                        principalTable: "product_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_dependency_rules_product_templates_TargetProductTem~",
                        column: x => x.TargetProductTemplateId,
                        principalTable: "product_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "product_template_fields",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_template_fields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_template_fields_field_definitions_FieldDefinitionId",
                        column: x => x.FieldDefinitionId,
                        principalTable: "field_definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_product_template_fields_product_templates_ProductTemplateId",
                        column: x => x.ProductTemplateId,
                        principalTable: "product_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_template_unit_options",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitsPerPack = table.Column<int>(type: "integer", nullable: false),
                    PackPrice = table.Column<double>(type: "double precision", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_template_unit_options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_template_unit_options_product_templates_ProductTemp~",
                        column: x => x.ProductTemplateId,
                        principalTable: "product_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "order_form_fields",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FormId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_form_fields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_order_form_fields_field_definitions_FieldDefinitionId",
                        column: x => x.FieldDefinitionId,
                        principalTable: "field_definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_form_fields_order_forms_FormId",
                        column: x => x.FormId,
                        principalTable: "order_forms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_products_ProductTemplateId",
                table: "products",
                column: "ProductTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_order_statuses_OrderTemplateId_IsStarted",
                table: "order_statuses",
                columns: new[] { "OrderTemplateId", "IsStarted" },
                unique: true,
                filter: "\"IsStarted\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_order_status_transitions_OrderStatusId",
                table: "order_status_transitions",
                column: "OrderStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_field_values_FieldDefinitionId_ValueDateTime",
                table: "field_values",
                columns: new[] { "FieldDefinitionId", "ValueDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_FieldDefinitionId_ValueNumber",
                table: "field_values",
                columns: new[] { "FieldDefinitionId", "ValueNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_FieldDefinitionId_ValueString",
                table: "field_values",
                columns: new[] { "FieldDefinitionId", "ValueString" });

            migrationBuilder.CreateIndex(
                name: "IX_field_values_OwnerType_OwnerId_FieldDefinitionId",
                table: "field_values",
                columns: new[] { "OwnerType", "OwnerId", "FieldDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_field_definitions_CompanyId",
                table: "field_definitions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_field_definitions_CompanyId_Key",
                table: "field_definitions",
                columns: new[] { "CompanyId", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_field_definitions_LogicalType",
                table: "field_definitions",
                column: "LogicalType");

            migrationBuilder.CreateIndex(
                name: "IX_order_form_fields_FieldDefinitionId",
                table: "order_form_fields",
                column: "FieldDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_order_form_fields_FormId_FieldDefinitionId",
                table: "order_form_fields",
                columns: new[] { "FormId", "FieldDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_order_form_fields_FormId_Order",
                table: "order_form_fields",
                columns: new[] { "FormId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_order_forms_OrderTemplateId_Order",
                table: "order_forms",
                columns: new[] { "OrderTemplateId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_order_templates_CompanyId",
                table: "order_templates",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_order_templates_CompanyId_Name",
                table: "order_templates",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_dependency_rules_ProductTemplateId",
                table: "product_dependency_rules",
                column: "ProductTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_product_dependency_rules_ProductTemplateId_TargetProductTem~",
                table: "product_dependency_rules",
                columns: new[] { "ProductTemplateId", "TargetProductTemplateId" });

            migrationBuilder.CreateIndex(
                name: "IX_product_dependency_rules_TargetProductTemplateId",
                table: "product_dependency_rules",
                column: "TargetProductTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_product_template_fields_FieldDefinitionId",
                table: "product_template_fields",
                column: "FieldDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_product_template_fields_ProductTemplateId_FieldDefinitionId",
                table: "product_template_fields",
                columns: new[] { "ProductTemplateId", "FieldDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_template_fields_ProductTemplateId_Order",
                table: "product_template_fields",
                columns: new[] { "ProductTemplateId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_product_template_unit_options_ProductTemplateId",
                table: "product_template_unit_options",
                column: "ProductTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_product_templates_CategoryId",
                table: "product_templates",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_product_templates_CompanyId",
                table: "product_templates",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_product_templates_CompanyId_Name",
                table: "product_templates",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_field_values_field_definitions_FieldDefinitionId",
                table: "field_values",
                column: "FieldDefinitionId",
                principalTable: "field_definitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_order_status_transitions_order_statuses_OrderStatusId",
                table: "order_status_transitions",
                column: "OrderStatusId",
                principalTable: "order_statuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_order_statuses_order_templates_OrderTemplateId",
                table: "order_statuses",
                column: "OrderTemplateId",
                principalTable: "order_templates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_product_categories_product_categories_ParentCategoryId",
                table: "product_categories",
                column: "ParentCategoryId",
                principalTable: "product_categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_products_product_templates_ProductTemplateId",
                table: "products",
                column: "ProductTemplateId",
                principalTable: "product_templates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_field_values_field_definitions_FieldDefinitionId",
                table: "field_values");

            migrationBuilder.DropForeignKey(
                name: "FK_order_status_transitions_order_statuses_OrderStatusId",
                table: "order_status_transitions");

            migrationBuilder.DropForeignKey(
                name: "FK_order_statuses_order_templates_OrderTemplateId",
                table: "order_statuses");

            migrationBuilder.DropForeignKey(
                name: "FK_product_categories_product_categories_ParentCategoryId",
                table: "product_categories");

            migrationBuilder.DropForeignKey(
                name: "FK_products_product_templates_ProductTemplateId",
                table: "products");

            migrationBuilder.DropTable(
                name: "order_form_fields");

            migrationBuilder.DropTable(
                name: "product_dependency_rules");

            migrationBuilder.DropTable(
                name: "product_template_fields");

            migrationBuilder.DropTable(
                name: "product_template_unit_options");

            migrationBuilder.DropTable(
                name: "order_forms");

            migrationBuilder.DropTable(
                name: "field_definitions");

            migrationBuilder.DropTable(
                name: "product_templates");

            migrationBuilder.DropTable(
                name: "order_templates");

            migrationBuilder.DropIndex(
                name: "IX_products_ProductTemplateId",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_order_statuses_OrderTemplateId_IsStarted",
                table: "order_statuses");

            migrationBuilder.DropIndex(
                name: "IX_order_status_transitions_OrderStatusId",
                table: "order_status_transitions");

            migrationBuilder.DropIndex(
                name: "IX_field_values_FieldDefinitionId_ValueDateTime",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "IX_field_values_FieldDefinitionId_ValueNumber",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "IX_field_values_FieldDefinitionId_ValueString",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "IX_field_values_OwnerType_OwnerId_FieldDefinitionId",
                table: "field_values");

            migrationBuilder.DropColumn(
                name: "OrderStatusId",
                table: "order_status_transitions");

            migrationBuilder.DropColumn(
                name: "FieldDefinitionId",
                table: "field_values");

            migrationBuilder.AlterColumn<string>(
                name: "ProductTemplateId",
                table: "products",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "ProductTemplateName",
                table: "products",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "TemplateId",
                table: "orders",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "OrderTemplateId",
                table: "order_statuses",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "FormId",
                table: "field_values",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FieldId",
                table: "field_values",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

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
        }
    }
}
