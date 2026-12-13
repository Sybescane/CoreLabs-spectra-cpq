using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.CPQ.Framework.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMinimalUpdateTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "FormId",
                table: "field_values",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
