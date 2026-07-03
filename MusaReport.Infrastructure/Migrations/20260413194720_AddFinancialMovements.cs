using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusaReport.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialMovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinancialMovements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SubCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Origin = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialMovements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinancialMovements_Date",
                table: "FinancialMovements",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialMovements_ReferenceId",
                table: "FinancialMovements",
                column: "ReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialMovements_Type",
                table: "FinancialMovements",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinancialMovements");
        }
    }
}
