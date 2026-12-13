using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialWebPricesJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "web_price_jobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    SourceObjectName = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    ResultObjectName = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MaxLinks = table.Column<int>(type: "integer", nullable: false),
                    ProductColumn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastError = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    LockedUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LockedBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AuditInfo_CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    AuditInfo_UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuditInfo_UpdatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_price_jobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "web_price_job_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowNumber = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Query = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Error = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    LockedUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_price_job_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_web_price_job_items_web_price_jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "web_price_jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "web_price_job_candidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    SourceName = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    SourceDomain = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    SearchTitle = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ExtractedProductName = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ExtractionMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_price_job_candidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_web_price_job_candidates_web_price_job_items_JobItemId",
                        column: x => x.JobItemId,
                        principalTable: "web_price_job_items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_candidates_JobItemId",
                table: "web_price_job_candidates",
                column: "JobItemId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_JobId",
                table: "web_price_job_items",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_JobId_RowNumber",
                table: "web_price_job_items",
                columns: new[] { "JobId", "RowNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_LockedUntil",
                table: "web_price_job_items",
                column: "LockedUntil");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_Status",
                table: "web_price_job_items",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_jobs_CompanyId",
                table: "web_price_jobs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_jobs_LockedUntil",
                table: "web_price_jobs",
                column: "LockedUntil");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_jobs_Status",
                table: "web_price_jobs",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "web_price_job_candidates");

            migrationBuilder.DropTable(
                name: "web_price_job_items");

            migrationBuilder.DropTable(
                name: "web_price_jobs");
        }
    }
}
