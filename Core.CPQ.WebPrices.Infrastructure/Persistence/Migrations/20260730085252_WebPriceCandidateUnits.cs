using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WebPriceCandidateUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ConversionFactor",
                table: "web_price_job_candidates",
                type: "numeric(18,6)",
                precision: 18,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceCurrency",
                table: "web_price_job_candidates",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "RUB");

            migrationBuilder.AddColumn<decimal>(
                name: "SourcePrice",
                table: "web_price_job_candidates",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SourceUnit",
                table: "web_price_job_candidates",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "web_price_job_candidates",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE web_price_job_candidates
                SET "SourcePrice" = "UnitPrice",
                    "SourceCurrency" = "Currency"
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConversionFactor",
                table: "web_price_job_candidates");

            migrationBuilder.DropColumn(
                name: "SourceCurrency",
                table: "web_price_job_candidates");

            migrationBuilder.DropColumn(
                name: "SourcePrice",
                table: "web_price_job_candidates");

            migrationBuilder.DropColumn(
                name: "SourceUnit",
                table: "web_price_job_candidates");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "web_price_job_candidates");
        }
    }
}
