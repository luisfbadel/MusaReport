using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusaReport.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExternalOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "ProductCatalogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerType",
                table: "ProductCatalogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ExternalOwners",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommissionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalOwners", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductCatalogs_OwnerId",
                table: "ProductCatalogs",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductCatalogs_ExternalOwners_OwnerId",
                table: "ProductCatalogs",
                column: "OwnerId",
                principalTable: "ExternalOwners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductCatalogs_ExternalOwners_OwnerId",
                table: "ProductCatalogs");

            migrationBuilder.DropTable(
                name: "ExternalOwners");

            migrationBuilder.DropIndex(
                name: "IX_ProductCatalogs_OwnerId",
                table: "ProductCatalogs");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "ProductCatalogs");

            migrationBuilder.DropColumn(
                name: "OwnerType",
                table: "ProductCatalogs");
        }
    }
}
