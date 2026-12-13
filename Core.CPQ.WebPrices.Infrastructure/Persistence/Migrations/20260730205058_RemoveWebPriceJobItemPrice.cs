using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWebPriceJobItemPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM web_price_job_items item
                        WHERE item."Status" = 'Found'
                          AND NOT EXISTS (
                              SELECT 1
                              FROM web_price_job_candidates candidate
                              WHERE candidate."JobItemId" = item."Id")
                    ) THEN
                        RAISE EXCEPTION 'Cannot drop web_price_job_items.Price because found items without candidates exist.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "web_price_job_items");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "web_price_job_items");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "web_price_job_items",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "RUB");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "web_price_job_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);
        }
    }
}
