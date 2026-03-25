using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Debits_DebitId",
                table: "Photos");

            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Inventories_InventoryId",
                table: "Photos");

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Debits_DebitId",
                table: "Photos",
                column: "DebitId",
                principalTable: "Debits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Inventories_InventoryId",
                table: "Photos",
                column: "InventoryId",
                principalTable: "Inventories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Debits_DebitId",
                table: "Photos");

            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Inventories_InventoryId",
                table: "Photos");

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Debits_DebitId",
                table: "Photos",
                column: "DebitId",
                principalTable: "Debits",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Inventories_InventoryId",
                table: "Photos",
                column: "InventoryId",
                principalTable: "Inventories",
                principalColumn: "Id");
        }
    }
}
