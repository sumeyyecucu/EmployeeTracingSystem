using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Roles_RoleId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_PermissionGroupEntityRoleEntity_Roles_RolesId",
                table: "PermissionGroupEntityRoleEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "RoleEntity");

            migrationBuilder.AddColumn<string>(
                name: "NormalizedName",
                table: "InventoryTypes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoleEntity",
                table: "RoleEntity",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTypes_NormalizedName",
                table: "InventoryTypes",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_RoleEntity_RoleId",
                table: "AspNetUsers",
                column: "RoleId",
                principalTable: "RoleEntity",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PermissionGroupEntityRoleEntity_RoleEntity_RolesId",
                table: "PermissionGroupEntityRoleEntity",
                column: "RolesId",
                principalTable: "RoleEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_RoleEntity_RoleId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_PermissionGroupEntityRoleEntity_RoleEntity_RolesId",
                table: "PermissionGroupEntityRoleEntity");

            migrationBuilder.DropIndex(
                name: "IX_InventoryTypes_NormalizedName",
                table: "InventoryTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoleEntity",
                table: "RoleEntity");

            migrationBuilder.DropColumn(
                name: "NormalizedName",
                table: "InventoryTypes");

            migrationBuilder.RenameTable(
                name: "RoleEntity",
                newName: "Roles");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Roles_RoleId",
                table: "AspNetUsers",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PermissionGroupEntityRoleEntity_Roles_RolesId",
                table: "PermissionGroupEntityRoleEntity",
                column: "RolesId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
