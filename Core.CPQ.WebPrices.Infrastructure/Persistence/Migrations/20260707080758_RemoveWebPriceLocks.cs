using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWebPriceLocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_web_price_jobs_LockedUntil",
                table: "web_price_jobs");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_items_LockedUntil",
                table: "web_price_job_items");

            migrationBuilder.DropColumn(
                name: "LockedBy",
                table: "web_price_jobs");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                table: "web_price_jobs");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                table: "web_price_job_items");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LockedBy",
                table: "web_price_jobs",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntil",
                table: "web_price_jobs",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntil",
                table: "web_price_job_items",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_web_price_jobs_LockedUntil",
                table: "web_price_jobs",
                column: "LockedUntil");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_LockedUntil",
                table: "web_price_job_items",
                column: "LockedUntil");
        }
    }
}
