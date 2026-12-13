using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Framework.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProductConfiguratorFromAppDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "field_values");

            migrationBuilder.DropTable(
                name: "order_comments");

            migrationBuilder.DropTable(
                name: "order_form_fields");

            migrationBuilder.DropTable(
                name: "order_status_transitions");

            migrationBuilder.DropTable(
                name: "product_dependency_rules");

            migrationBuilder.DropTable(
                name: "product_template_fields");

            migrationBuilder.DropTable(
                name: "product_template_unit_options");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "order_forms");

            migrationBuilder.DropTable(
                name: "field_definitions");

            migrationBuilder.DropTable(
                name: "OrderVariant");

            migrationBuilder.DropTable(
                name: "product_templates");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "product_categories");

            migrationBuilder.DropTable(
                name: "order_statuses");

            migrationBuilder.DropTable(
                name: "order_templates");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "field_definitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Config = table.Column<string>(type: "jsonb", nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                    Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LogicalType = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    StorageType = table.Column<int>(type: "integer", nullable: false)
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
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<string>(type: "text", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "product_categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentCategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_categories_product_categories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "product_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "field_values",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FormId = table.Column<Guid>(type: "uuid", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerType = table.Column<int>(type: "integer", nullable: false),
                    ValueBool = table.Column<bool>(type: "boolean", nullable: true),
                    ValueDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ValueGuid = table.Column<Guid>(type: "uuid", nullable: true),
                    ValueJson = table.Column<string>(type: "jsonb", nullable: true),
                    ValueNumber = table.Column<double>(type: "double precision", nullable: true),
                    ValueString = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_field_values", x => x.Id);
                    table.ForeignKey(
                        name: "FK_field_values_field_definitions_FieldDefinitionId",
                        column: x => x.FieldDefinitionId,
                        principalTable: "field_definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                name: "order_statuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Color = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsFinal = table.Column<bool>(type: "boolean", nullable: false),
                    IsStarted = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_statuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_order_statuses_order_templates_OrderTemplateId",
                        column: x => x.OrderTemplateId,
                        principalTable: "order_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_templates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    base_price = table.Column<double>(type: "double precision", nullable: false),
                    pricing_mode = table.Column<int>(type: "integer", nullable: false),
                    unit_price_formula = table.Column<string>(type: "text", nullable: true)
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
                name: "order_form_fields",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    FormId = table.Column<Guid>(type: "uuid", nullable: false),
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

            migrationBuilder.CreateTable(
                name: "order_status_transitions",
                columns: table => new
                {
                    FromStatusId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToStatusId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderStatusId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_status_transitions", x => new { x.FromStatusId, x.ToStatusId });
                    table.ForeignKey(
                        name: "FK_order_status_transitions_order_statuses_FromStatusId",
                        column: x => x.FromStatusId,
                        principalTable: "order_statuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_order_status_transitions_order_statuses_OrderStatusId",
                        column: x => x.OrderStatusId,
                        principalTable: "order_statuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_order_status_transitions_order_statuses_ToStatusId",
                        column: x => x.ToStatusId,
                        principalTable: "order_statuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentStatusId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uuid", maxLength: 100, nullable: false),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<string>(type: "text", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<string>(type: "text", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "product_dependency_rules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConditionFormula = table.Column<string>(type: "text", nullable: true),
                    QuantityFormula = table.Column<string>(type: "text", nullable: false)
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
                    FieldDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    PackPrice = table.Column<double>(type: "double precision", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitsPerPack = table.Column<int>(type: "integer", nullable: false)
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
                name: "order_comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", maxLength: 100, nullable: false),
                    AuthorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContentJson = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_order_comments_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderVariant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsPriority = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderVariant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderVariant_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", maxLength: 100, nullable: false),
                    VariantId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<string>(type: "text", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_products_OrderVariant_VariantId",
                        column: x => x.VariantId,
                        principalTable: "OrderVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_products_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_products_product_templates_ProductTemplateId",
                        column: x => x.ProductTemplateId,
                        principalTable: "product_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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
                name: "IX_field_values_CompanyId",
                table: "field_values",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_field_values_CompanyId_OwnerType_OwnerId",
                table: "field_values",
                columns: new[] { "CompanyId", "OwnerType", "OwnerId" });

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
                name: "IX_order_comments_CompanyId",
                table: "order_comments",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_order_comments_OrderId",
                table: "order_comments",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_order_comments_OrderId_CreatedAt",
                table: "order_comments",
                columns: new[] { "OrderId", "CreatedAt" });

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
                name: "IX_order_status_transitions_OrderStatusId",
                table: "order_status_transitions",
                column: "OrderStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_order_status_transitions_ToStatusId",
                table: "order_status_transitions",
                column: "ToStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_order_statuses_CompanyId",
                table: "order_statuses",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_order_statuses_OrderTemplateId",
                table: "order_statuses",
                column: "OrderTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_order_statuses_OrderTemplateId_IsStarted",
                table: "order_statuses",
                columns: new[] { "OrderTemplateId", "IsStarted" },
                unique: true,
                filter: "\"IsStarted\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_order_statuses_OrderTemplateId_Name",
                table: "order_statuses",
                columns: new[] { "OrderTemplateId", "Name" },
                unique: true);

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
                name: "IX_orders_CompanyId",
                table: "orders",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_orders_CompanyId_Number",
                table: "orders",
                columns: new[] { "CompanyId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_orders_CurrentStatusId",
                table: "orders",
                column: "CurrentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_orders_TemplateId",
                table: "orders",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderVariant_OrderId",
                table: "OrderVariant",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_CompanyId",
                table: "product_categories",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_CompanyId_ParentCategoryId_Name",
                table: "product_categories",
                columns: new[] { "CompanyId", "ParentCategoryId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_ParentCategoryId",
                table: "product_categories",
                column: "ParentCategoryId");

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

            migrationBuilder.CreateIndex(
                name: "IX_products_CompanyId",
                table: "products",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_products_OrderId",
                table: "products",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_products_OrderId_VariantId",
                table: "products",
                columns: new[] { "OrderId", "VariantId" });

            migrationBuilder.CreateIndex(
                name: "IX_products_ProductTemplateId",
                table: "products",
                column: "ProductTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_products_VariantId",
                table: "products",
                column: "VariantId");
        }
    }
}
