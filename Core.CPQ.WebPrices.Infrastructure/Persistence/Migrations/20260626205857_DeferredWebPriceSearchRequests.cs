using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DeferredWebPriceSearchRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SearchMode",
                table: "web_price_jobs",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Sync");

            migrationBuilder.AddColumn<Guid>(
                name: "ActiveSearchRequestId",
                table: "web_price_job_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "web_price_search_requests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Query = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    MaxLinks = table.Column<int>(type: "integer", nullable: false),
                    OperationId = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastPolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextPollAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PollAttempts = table.Column<int>(type: "integer", nullable: false),
                    LinksJson = table.Column<string>(type: "jsonb", nullable: false),
                    Error = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_price_search_requests", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_web_price_jobs_SearchMode",
                table: "web_price_jobs",
                column: "SearchMode");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_ActiveSearchRequestId",
                table: "web_price_job_items",
                column: "ActiveSearchRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_requests_JobId",
                table: "web_price_search_requests",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_requests_JobItemId",
                table: "web_price_search_requests",
                column: "JobItemId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_requests_JobItemId_Status",
                table: "web_price_search_requests",
                columns: new[] { "JobItemId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_requests_OperationId",
                table: "web_price_search_requests",
                column: "OperationId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_search_requests_Status_NextPollAt",
                table: "web_price_search_requests",
                columns: new[] { "Status", "NextPollAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "web_price_search_requests");

            migrationBuilder.DropIndex(
                name: "IX_web_price_jobs_SearchMode",
                table: "web_price_jobs");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_items_ActiveSearchRequestId",
                table: "web_price_job_items");

            migrationBuilder.DropColumn(
                name: "SearchMode",
                table: "web_price_jobs");

            migrationBuilder.DropColumn(
                name: "ActiveSearchRequestId",
                table: "web_price_job_items");
        }
    }
}
