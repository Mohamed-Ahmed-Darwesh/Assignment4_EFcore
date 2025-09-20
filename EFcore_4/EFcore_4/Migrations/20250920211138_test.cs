using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFcore_4.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "Emp_Qualifications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Emp_Qualifications_EmployeeId",
                table: "Emp_Qualifications",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Emp_Qualifications_Employees_EmployeeId",
                table: "Emp_Qualifications",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Emp_Qualifications_Employees_EmployeeId",
                table: "Emp_Qualifications");

            migrationBuilder.DropIndex(
                name: "IX_Emp_Qualifications_EmployeeId",
                table: "Emp_Qualifications");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Emp_Qualifications");
        }
    }
}
