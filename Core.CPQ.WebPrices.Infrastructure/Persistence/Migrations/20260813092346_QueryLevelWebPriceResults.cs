using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class QueryLevelWebPriceResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_web_price_job_candidates_web_price_job_items_JobItemId",
                table: "web_price_job_candidates");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_candidates_JobItemId",
                table: "web_price_job_candidates");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_items_ActiveSearchRequestId",
                table: "web_price_job_items");

            migrationBuilder.AddColumn<Guid>(
                name: "QueryResultId",
                table: "web_price_job_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "QueryResultId",
                table: "web_price_job_candidates",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "web_price_query_results",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    Query = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    QueryKey = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    MaxLinks = table.Column<int>(type: "integer", nullable: false),
                    SearchMode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Error = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    LinksJson = table.Column<string>(type: "jsonb", nullable: false),
                    OperationId = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastPolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextPollAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PollAttempts = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_price_query_results", x => x.Id);
                    table.ForeignKey(
                        name: "FK_web_price_query_results_web_price_jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "web_price_jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                CREATE TEMP TABLE "__web_price_query_migration" ON COMMIT DROP AS
                WITH normalized_items AS (
                    SELECT
                        item."Id" AS "ItemId",
                        item."JobId",
                        item."Query",
                        CASE
                            WHEN regexp_replace(replace(replace(lower(btrim(item."Query")), 'ё', 'е'), chr(776), ''), '\s+', ' ', 'g') = ''
                            THEN item."Id"::text
                            ELSE regexp_replace(replace(replace(lower(btrim(item."Query")), 'ё', 'е'), chr(776), ''), '\s+', ' ', 'g')
                        END AS "QueryKey",
                        item."Status",
                        item."Error",
                        item."StartedAt",
                        item."FinishedAt",
                        item."Attempts",
                        item."ActiveSearchRequestId"
                    FROM web_price_job_items item
                ),
                canonical_items AS (
                    SELECT DISTINCT ON (normalized_items."JobId", normalized_items."QueryKey")
                        normalized_items.*
                    FROM normalized_items
                    ORDER BY
                        normalized_items."JobId",
                        normalized_items."QueryKey",
                        CASE normalized_items."Status"
                            WHEN 'Found' THEN 0
                            WHEN 'NoPriceFound' THEN 1
                            WHEN 'NoLinks' THEN 2
                            WHEN 'SearchFailed' THEN 3
                            WHEN 'Cancelled' THEN 4
                            WHEN 'WaitingSearchResult' THEN 5
                            WHEN 'Processing' THEN 6
                            ELSE 7
                        END,
                        normalized_items."FinishedAt" DESC NULLS LAST,
                        normalized_items."StartedAt" DESC NULLS LAST,
                        normalized_items."ItemId"
                )
                SELECT
                    normalized_items."ItemId",
                    (md5(normalized_items."JobId"::text || ':' || normalized_items."QueryKey"))::uuid AS "QueryResultId",
                    normalized_items."JobId",
                    canonical_items."ItemId" AS "CanonicalItemId",
                    canonical_items."Query",
                    normalized_items."QueryKey",
                    canonical_items."Status",
                    canonical_items."Error",
                    canonical_items."StartedAt",
                    canonical_items."FinishedAt",
                    canonical_items."Attempts",
                    canonical_items."ActiveSearchRequestId"
                FROM normalized_items
                INNER JOIN canonical_items
                    ON canonical_items."JobId" = normalized_items."JobId"
                   AND canonical_items."QueryKey" = normalized_items."QueryKey";

                INSERT INTO web_price_query_results (
                    "Id",
                    "JobId",
                    "Query",
                    "QueryKey",
                    "MaxLinks",
                    "SearchMode",
                    "Status",
                    "Error",
                    "LinksJson",
                    "OperationId",
                    "CreatedAt",
                    "SubmittedAt",
                    "LastPolledAt",
                    "NextPollAt",
                    "CompletedAt",
                    "ExpiresAt",
                    "PollAttempts")
                SELECT
                    migration."QueryResultId",
                    migration."JobId",
                    migration."Query",
                    migration."QueryKey",
                    job."MaxLinks",
                    job."SearchMode",
                    migration."Status",
                    COALESCE(migration."Error", ''),
                    COALESCE(links."LinksJson", request."LinksJson", '[]'::jsonb),
                    COALESCE(request."OperationId", ''),
                    COALESCE(
                        migration."StartedAt",
                        request."SubmittedAt",
                        request."CreatedAt",
                        job."StartedAt",
                        job."AuditInfo_CreatedAt"),
                    request."SubmittedAt",
                    request."LastPolledAt",
                    CASE
                        WHEN migration."Status" = 'WaitingSearchResult'
                        THEN request."NextPollAt"
                        ELSE NULL
                    END,
                    CASE
                        WHEN migration."Status" NOT IN ('Pending', 'Processing', 'WaitingSearchResult')
                        THEN COALESCE(
                            migration."FinishedAt",
                            request."FinishedAt",
                            migration."StartedAt",
                            job."AuditInfo_UpdatedAt",
                            job."AuditInfo_CreatedAt")
                        ELSE NULL
                    END,
                    NULL,
                    COALESCE(request."PollAttempts", migration."Attempts", 0)
                FROM "__web_price_query_migration" migration
                INNER JOIN web_price_jobs job ON job."Id" = migration."JobId"
                LEFT JOIN web_price_search_links links ON links."JobItemId" = migration."CanonicalItemId"
                LEFT JOIN LATERAL (
                    SELECT
                        search_request.*
                    FROM web_price_search_requests search_request
                    WHERE search_request."JobItemId" = migration."CanonicalItemId"
                    ORDER BY
                        CASE
                            WHEN migration."ActiveSearchRequestId" IS NOT NULL
                                 AND search_request."Id" = migration."ActiveSearchRequestId"
                            THEN 0
                            ELSE 1
                        END,
                        search_request."CreatedAt" DESC,
                        search_request."Id"
                    LIMIT 1
                ) request ON true
                WHERE migration."ItemId" = migration."CanonicalItemId";

                UPDATE web_price_job_items item
                SET
                    "QueryResultId" = migration."QueryResultId",
                    "Status" = query_result."Status",
                    "Error" = query_result."Error",
                    "StartedAt" = CASE
                        WHEN query_result."Status" = 'Pending'
                        THEN NULL
                        ELSE COALESCE(
                            item."StartedAt",
                            query_result."SubmittedAt",
                            query_result."LastPolledAt",
                            query_result."CompletedAt",
                            query_result."CreatedAt")
                    END,
                    "FinishedAt" = query_result."CompletedAt"
                FROM "__web_price_query_migration" migration
                INNER JOIN web_price_query_results query_result
                    ON query_result."Id" = migration."QueryResultId"
                WHERE item."Id" = migration."ItemId";

                UPDATE web_price_job_candidates candidate
                SET "QueryResultId" = migration."QueryResultId"
                FROM "__web_price_query_migration" migration
                WHERE candidate."JobItemId" = migration."CanonicalItemId"
                  AND migration."ItemId" = migration."CanonicalItemId";

                DELETE FROM web_price_job_candidates
                WHERE "QueryResultId" IS NULL;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "QueryResultId",
                table: "web_price_job_items",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "QueryResultId",
                table: "web_price_job_candidates",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "ActiveSearchRequestId",
                table: "web_price_job_items");

            migrationBuilder.DropColumn(
                name: "Query",
                table: "web_price_job_items");

            migrationBuilder.DropColumn(
                name: "JobItemId",
                table: "web_price_job_candidates");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_candidates_QueryResultId",
                table: "web_price_job_candidates",
                column: "QueryResultId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_JobId_QueryResultId",
                table: "web_price_job_items",
                columns: new[] { "JobId", "QueryResultId" });

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_QueryResultId",
                table: "web_price_job_items",
                column: "QueryResultId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_query_results_ExpiresAt",
                table: "web_price_query_results",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_query_results_JobId",
                table: "web_price_query_results",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_query_results_JobId_QueryKey",
                table: "web_price_query_results",
                columns: new[] { "JobId", "QueryKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_web_price_query_results_OperationId",
                table: "web_price_query_results",
                column: "OperationId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_query_results_Status",
                table: "web_price_query_results",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_query_results_Status_NextPollAt",
                table: "web_price_query_results",
                columns: new[] { "Status", "NextPollAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_web_price_job_candidates_web_price_query_results_QueryResul~",
                table: "web_price_job_candidates",
                column: "QueryResultId",
                principalTable: "web_price_query_results",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_web_price_job_items_web_price_query_results_QueryResultId",
                table: "web_price_job_items",
                column: "QueryResultId",
                principalTable: "web_price_query_results",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_web_price_job_candidates_web_price_query_results_QueryResul~",
                table: "web_price_job_candidates");

            migrationBuilder.DropForeignKey(
                name: "FK_web_price_job_items_web_price_query_results_QueryResultId",
                table: "web_price_job_items");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_candidates_QueryResultId",
                table: "web_price_job_candidates");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_items_JobId_QueryResultId",
                table: "web_price_job_items");

            migrationBuilder.DropIndex(
                name: "IX_web_price_job_items_QueryResultId",
                table: "web_price_job_items");

            migrationBuilder.AddColumn<Guid>(
                name: "JobItemId",
                table: "web_price_job_candidates",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ActiveSearchRequestId",
                table: "web_price_job_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Query",
                table: "web_price_job_items",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE web_price_job_items item
                SET "Query" = query_result."Query"
                FROM web_price_query_results query_result
                WHERE item."QueryResultId" = query_result."Id";

                UPDATE web_price_job_candidates candidate
                SET "JobItemId" = canonical_item."Id"
                FROM (
                    SELECT DISTINCT ON (item."QueryResultId")
                        item."QueryResultId",
                        item."Id"
                    FROM web_price_job_items item
                    ORDER BY item."QueryResultId", item."RowNumber", item."Id"
                ) canonical_item
                WHERE candidate."QueryResultId" = canonical_item."QueryResultId";
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Query",
                table: "web_price_job_items",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "JobItemId",
                table: "web_price_job_candidates",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "QueryResultId",
                table: "web_price_job_items");

            migrationBuilder.DropColumn(
                name: "QueryResultId",
                table: "web_price_job_candidates");

            migrationBuilder.DropTable(
                name: "web_price_query_results");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_candidates_JobItemId",
                table: "web_price_job_candidates",
                column: "JobItemId");

            migrationBuilder.CreateIndex(
                name: "IX_web_price_job_items_ActiveSearchRequestId",
                table: "web_price_job_items",
                column: "ActiveSearchRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_web_price_job_candidates_web_price_job_items_JobItemId",
                table: "web_price_job_candidates",
                column: "JobItemId",
                principalTable: "web_price_job_items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
