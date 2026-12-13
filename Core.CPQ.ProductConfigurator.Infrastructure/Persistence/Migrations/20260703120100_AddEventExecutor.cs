using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ProductConfiguratorDbContext))]
[Migration("20260703120100_AddEventExecutor")]
public partial class AddEventExecutor : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ExecutorId",
            table: "events",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_events_CompanyId_ExecutorId_StartedAt_EndsAt",
            table: "events",
            columns: ["CompanyId", "ExecutorId", "StartedAt", "EndsAt"]);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_events_CompanyId_ExecutorId_StartedAt_EndsAt",
            table: "events");

        migrationBuilder.DropColumn(
            name: "ExecutorId",
            table: "events");
    }
}
