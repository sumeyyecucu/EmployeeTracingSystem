using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Employees_EmployeeEntityId",
                table: "Debits");

            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Debits_DebitEntityId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Photos_DebitEntityId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Debits_EmployeeEntityId",
                table: "Debits");

            migrationBuilder.DropColumn(
                name: "DebitEntityId",
                table: "Photos");

            migrationBuilder.DropColumn(
                name: "DebitId",
                table: "Inventories");

            migrationBuilder.DropColumn(
                name: "EmployeeEntityId",
                table: "Debits");

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "Debits",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "DebitEntityInventoryEntity",
                columns: table => new
                {
                    DebitsId = table.Column<Guid>(type: "uuid", nullable: false),
                    InventoryId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DebitEntityInventoryEntity", x => new { x.DebitsId, x.InventoryId });
                    table.ForeignKey(
                        name: "FK_DebitEntityInventoryEntity_Debits_DebitsId",
                        column: x => x.DebitsId,
                        principalTable: "Debits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DebitEntityInventoryEntity_Inventories_InventoryId",
                        column: x => x.InventoryId,
                        principalTable: "Inventories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Debits_EmployeeId",
                table: "Debits",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitEntityInventoryEntity_InventoryId",
                table: "DebitEntityInventoryEntity",
                column: "InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits");

            migrationBuilder.DropTable(
                name: "DebitEntityInventoryEntity");

            migrationBuilder.DropIndex(
                name: "IX_Debits_EmployeeId",
                table: "Debits");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Debits");

            migrationBuilder.AddColumn<Guid>(
                name: "DebitEntityId",
                table: "Photos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DebitId",
                table: "Inventories",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeEntityId",
                table: "Debits",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Photos_DebitEntityId",
                table: "Photos",
                column: "DebitEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Debits_EmployeeEntityId",
                table: "Debits",
                column: "EmployeeEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Employees_EmployeeEntityId",
                table: "Debits",
                column: "EmployeeEntityId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Debits_DebitEntityId",
                table: "Photos",
                column: "DebitEntityId",
                principalTable: "Debits",
                principalColumn: "Id");
        }
    }
}
