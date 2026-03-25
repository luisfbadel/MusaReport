using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusaReport.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductsSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductCatalogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCatalogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportEntryProductCatalogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceSnapshot = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReportEntryId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportEntryProductCatalogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportEntryProductCatalogs_ReportEntries_ReportEntryId",
                        column: x => x.ReportEntryId,
                        principalTable: "ReportEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportEntryProductCatalogs_ReportEntries_ReportEntryId1",
                        column: x => x.ReportEntryId1,
                        principalTable: "ReportEntries",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductCatalogs_Name",
                table: "ProductCatalogs",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_ReportEntryProductCatalogs_ReportEntryId",
                table: "ReportEntryProductCatalogs",
                column: "ReportEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportEntryProductCatalogs_ReportEntryId1",
                table: "ReportEntryProductCatalogs",
                column: "ReportEntryId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductCatalogs");

            migrationBuilder.DropTable(
                name: "ReportEntryProductCatalogs");
        }
    }
}
