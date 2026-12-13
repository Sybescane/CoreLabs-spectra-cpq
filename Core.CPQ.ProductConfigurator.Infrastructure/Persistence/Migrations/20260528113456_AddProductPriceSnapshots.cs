using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductPriceSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "product_price_snapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    VariantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductTemplateVersion = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    PricingMode = table.Column<int>(type: "integer", nullable: false),
                    CalculatedSourceType = table.Column<int>(type: "integer", nullable: false),
                    SelectedSourceType = table.Column<int>(type: "integer", nullable: false),
                    CalculatedUnitPrice = table.Column<double>(type: "double precision", nullable: true),
                    CalculatedTotalPrice = table.Column<double>(type: "double precision", nullable: true),
                    FinalUnitPrice = table.Column<double>(type: "double precision", nullable: false),
                    FinalTotalPrice = table.Column<double>(type: "double precision", nullable: false),
                    SourceName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    CalculationMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsManualOverride = table.Column<bool>(type: "boolean", nullable: false),
                    OverrideReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PricedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SupersededAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SupersededBy = table.Column<Guid>(type: "uuid", nullable: true),
                    PackagingJson = table.Column<string>(type: "jsonb", nullable: true),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<string>(type: "text", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<string>(type: "text", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_price_snapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_price_snapshots_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_product_price_snapshots_CompanyId",
                table: "product_price_snapshots",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_product_price_snapshots_CompanyId_ProductId_PricedAt",
                table: "product_price_snapshots",
                columns: new[] { "CompanyId", "ProductId", "PricedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_product_price_snapshots_OrderId",
                table: "product_price_snapshots",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_product_price_snapshots_ProductId",
                table: "product_price_snapshots",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_product_price_snapshots_ProductId_Status",
                table: "product_price_snapshots",
                columns: new[] { "ProductId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_product_price_snapshots_VariantId",
                table: "product_price_snapshots",
                column: "VariantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "product_price_snapshots");
        }
    }
}
