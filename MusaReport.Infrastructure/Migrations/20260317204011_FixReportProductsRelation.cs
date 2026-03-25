using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusaReport.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixReportProductsRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportEntryProductCatalogs_ReportEntries_ReportEntryId1",
                table: "ReportEntryProductCatalogs");

            migrationBuilder.DropIndex(
                name: "IX_ReportEntryProductCatalogs_ReportEntryId1",
                table: "ReportEntryProductCatalogs");

            migrationBuilder.DropColumn(
                name: "ReportEntryId1",
                table: "ReportEntryProductCatalogs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ReportEntryId1",
                table: "ReportEntryProductCatalogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportEntryProductCatalogs_ReportEntryId1",
                table: "ReportEntryProductCatalogs",
                column: "ReportEntryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportEntryProductCatalogs_ReportEntries_ReportEntryId1",
                table: "ReportEntryProductCatalogs",
                column: "ReportEntryId1",
                principalTable: "ReportEntries",
                principalColumn: "Id");
        }
    }
}
