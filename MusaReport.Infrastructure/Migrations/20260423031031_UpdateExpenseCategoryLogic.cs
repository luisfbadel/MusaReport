using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusaReport.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateExpenseCategoryLogic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "ExpenseCategories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "ExpenseCategories");
        }
    }
}
