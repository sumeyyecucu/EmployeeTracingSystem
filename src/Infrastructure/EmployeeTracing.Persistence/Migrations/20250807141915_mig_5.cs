using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeTracing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits");

            migrationBuilder.DropColumn(
                name: "AssignedEmployeeId",
                table: "Debits");

            migrationBuilder.AddColumn<Guid>(
                name: "DebitId",
                table: "Photos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeEntityId",
                table: "Documents",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "Debits",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateIndex(
                name: "IX_Photos_DebitId",
                table: "Photos",
                column: "DebitId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_EmployeeEntityId",
                table: "Documents",
                column: "EmployeeEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Employees_EmployeeEntityId",
                table: "Documents",
                column: "EmployeeEntityId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Debits_DebitId",
                table: "Photos",
                column: "DebitId",
                principalTable: "Debits",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits");

            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Employees_EmployeeEntityId",
                table: "Documents");

            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Debits_DebitId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Photos_DebitId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Documents_EmployeeEntityId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "DebitId",
                table: "Photos");

            migrationBuilder.DropColumn(
                name: "EmployeeEntityId",
                table: "Documents");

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
                name: "AssignedEmployeeId",
                table: "Debits",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Debits_Employees_EmployeeId",
                table: "Debits",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
