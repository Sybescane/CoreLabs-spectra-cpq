using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ProductConfiguratorDbContext))]
[Migration("20260703120000_ReplaceEventDurationWithEndsAt")]
public partial class ReplaceEventDurationWithEndsAt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "EndsAt",
            table: "events",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE events
            SET "EndsAt" = "StartedAt" + make_interval(secs => EXTRACT(EPOCH FROM "Duration"))
            """);

        migrationBuilder.AlterColumn<DateTime>(
            name: "EndsAt",
            table: "events",
            type: "timestamp with time zone",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "timestamp with time zone",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "Duration",
            table: "events");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<TimeOnly>(
            name: "Duration",
            table: "events",
            type: "time without time zone",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE events
            SET "Duration" = time '00:00:00' + ("EndsAt" - "StartedAt")
            """);

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "Duration",
            table: "events",
            type: "time without time zone",
            nullable: false,
            oldClrType: typeof(TimeOnly),
            oldType: "time without time zone",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "EndsAt",
            table: "events");
    }
}
