using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WebPriceSearchLinksStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "web_price_search_links",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    LinksJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_price_search_links", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_links_JobId",
                table: "web_price_search_links",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_links_JobItemId",
                table: "web_price_search_links",
                column: "JobItemId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "web_price_search_links");
        }
    }
}
