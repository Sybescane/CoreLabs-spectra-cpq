using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ProductConfiguratorDbContext))]
[Migration("20260716085000_FieldDefinitionsUseTypeColumn")]
public partial class FieldDefinitionsUseTypeColumn : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1
                    FROM information_schema.columns
                    WHERE table_schema = current_schema()
                      AND table_name = 'field_definitions'
                      AND column_name = 'LogicalType'
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM information_schema.columns
                    WHERE table_schema = current_schema()
                      AND table_name = 'field_definitions'
                      AND column_name = 'Type'
                )
                THEN
                    ALTER TABLE field_definitions RENAME COLUMN "LogicalType" TO "Type";
                END IF;
            END $$;
            """);

        migrationBuilder.Sql(
            """
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1
                    FROM pg_indexes
                    WHERE schemaname = current_schema()
                      AND tablename = 'field_definitions'
                      AND indexname = 'IX_field_definitions_LogicalType'
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM pg_indexes
                    WHERE schemaname = current_schema()
                      AND tablename = 'field_definitions'
                      AND indexname = 'IX_field_definitions_Type'
                )
                THEN
                    ALTER INDEX "IX_field_definitions_LogicalType" RENAME TO "IX_field_definitions_Type";
                END IF;
            END $$;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1
                    FROM information_schema.columns
                    WHERE table_schema = current_schema()
                      AND table_name = 'field_definitions'
                      AND column_name = 'Type'
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM information_schema.columns
                    WHERE table_schema = current_schema()
                      AND table_name = 'field_definitions'
                      AND column_name = 'LogicalType'
                )
                THEN
                    ALTER TABLE field_definitions RENAME COLUMN "Type" TO "LogicalType";
                END IF;
            END $$;
            """);

        migrationBuilder.Sql(
            """
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1
                    FROM pg_indexes
                    WHERE schemaname = current_schema()
                      AND tablename = 'field_definitions'
                      AND indexname = 'IX_field_definitions_Type'
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM pg_indexes
                    WHERE schemaname = current_schema()
                      AND tablename = 'field_definitions'
                      AND indexname = 'IX_field_definitions_LogicalType'
                )
                THEN
                    ALTER INDEX "IX_field_definitions_Type" RENAME TO "IX_field_definitions_LogicalType";
                END IF;
            END $$;
            """);
    }
}
