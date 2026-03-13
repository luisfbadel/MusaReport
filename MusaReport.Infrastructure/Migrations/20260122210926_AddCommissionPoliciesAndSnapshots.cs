using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusaReport.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCommissionPoliciesAndSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CommissionRateSnapshot",
                table: "ReportEntryServices",
                type: "decimal(6,4)",
                precision: 6,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LocalShareSnapshot",
                table: "ReportEntryServices",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfessionalShareSnapshot",
                table: "ReportEntryServices",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "ProfessionalCommissionPolicies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommissionRate = table.Column<decimal>(type: "decimal(6,4)", precision: 6, scale: 4, nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalCommissionPolicies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfessionalCommissionPolicies_Professionals_ProfessionalId",
                        column: x => x.ProfessionalId,
                        principalTable: "Professionals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalCommissionPolicies_ProfessionalId_ValidFrom",
                table: "ProfessionalCommissionPolicies",
                columns: new[] { "ProfessionalId", "ValidFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalCommissionPolicies_ProfessionalId_ValidTo",
                table: "ProfessionalCommissionPolicies",
                columns: new[] { "ProfessionalId", "ValidTo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfessionalCommissionPolicies");

            migrationBuilder.DropColumn(
                name: "CommissionRateSnapshot",
                table: "ReportEntryServices");

            migrationBuilder.DropColumn(
                name: "LocalShareSnapshot",
                table: "ReportEntryServices");

            migrationBuilder.DropColumn(
                name: "ProfessionalShareSnapshot",
                table: "ReportEntryServices");
        }
    }
}
