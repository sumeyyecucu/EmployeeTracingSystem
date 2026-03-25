using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits");

            migrationBuilder.DropTable(
                name: "DebitEntityInventoryEntity");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "Debits",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InventoryId",
                table: "Debits",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Debits_InventoryId",
                table: "Debits",
                column: "InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Inventories_InventoryId",
                table: "Debits",
                column: "InventoryId",
                principalTable: "Inventories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits");

            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Inventories_InventoryId",
                table: "Debits");

            migrationBuilder.DropIndex(
                name: "IX_Debits_InventoryId",
                table: "Debits");

            migrationBuilder.DropColumn(
                name: "InventoryId",
                table: "Debits");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "Debits",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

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
                name: "IX_DebitEntityInventoryEntity_InventoryId",
                table: "DebitEntityInventoryEntity",
                column: "InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
