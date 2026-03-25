using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Employees_EmployeeEntityId",
                table: "Documents");

            migrationBuilder.DropIndex(
                name: "IX_Documents_EmployeeEntityId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "EmployeeEntityId",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_EmployeeId",
                table: "Documents",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Employees_EmployeeId",
                table: "Documents",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Employees_EmployeeId",
                table: "Documents");

            migrationBuilder.DropIndex(
                name: "IX_Documents_EmployeeId",
                table: "Documents");

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeEntityId",
                table: "Documents",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_EmployeeEntityId",
                table: "Documents",
                column: "EmployeeEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Employees_EmployeeEntityId",
                table: "Documents",
                column: "EmployeeEntityId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
