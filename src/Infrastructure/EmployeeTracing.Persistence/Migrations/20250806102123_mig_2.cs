using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_InventoryTypes_InventoryTypeEntityId",
                table: "Inventories");

            migrationBuilder.DropIndex(
                name: "IX_Inventories_InventoryTypeEntityId",
                table: "Inventories");

            migrationBuilder.DropColumn(
                name: "InventoryTypeEntityId",
                table: "Inventories");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_InventoryTypeId",
                table: "Inventories",
                column: "InventoryTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_InventoryTypes_InventoryTypeId",
                table: "Inventories",
                column: "InventoryTypeId",
                principalTable: "InventoryTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_InventoryTypes_InventoryTypeId",
                table: "Inventories");

            migrationBuilder.DropIndex(
                name: "IX_Inventories_InventoryTypeId",
                table: "Inventories");

            migrationBuilder.AddColumn<Guid>(
                name: "InventoryTypeEntityId",
                table: "Inventories",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_InventoryTypeEntityId",
                table: "Inventories",
                column: "InventoryTypeEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_InventoryTypes_InventoryTypeEntityId",
                table: "Inventories",
                column: "InventoryTypeEntityId",
                principalTable: "InventoryTypes",
                principalColumn: "Id");
        }
    }
}
