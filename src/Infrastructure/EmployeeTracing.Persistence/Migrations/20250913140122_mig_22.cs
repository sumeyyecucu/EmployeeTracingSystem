using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Endpoints_MenuId",
                table: "Endpoints");

            migrationBuilder.AddColumn<string>(
                name: "Permission",
                table: "Endpoints",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Endpoints_MenuId_Code_HttpType",
                table: "Endpoints",
                columns: new[] { "MenuId", "Code", "HttpType" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Endpoints_MenuId_Code_HttpType",
                table: "Endpoints");

            migrationBuilder.DropColumn(
                name: "Permission",
                table: "Endpoints");

            migrationBuilder.CreateIndex(
                name: "IX_Endpoints_MenuId",
                table: "Endpoints",
                column: "MenuId");
        }
    }
}
