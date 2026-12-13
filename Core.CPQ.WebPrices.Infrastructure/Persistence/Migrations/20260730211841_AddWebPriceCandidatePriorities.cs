using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWebPriceCandidatePriorities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SourcePriority",
                table: "web_price_job_candidates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SourcePriorityReason",
                table: "web_price_job_candidates",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourcePriority",
                table: "web_price_job_candidates");

            migrationBuilder.DropColumn(
                name: "SourcePriorityReason",
                table: "web_price_job_candidates");
        }
    }
}
