using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppASPNETCoreCodeFirst_31._03._2023.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentIDDeptID",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_DepartmentIDDeptID",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "DepartmentIDDeptID",
                table: "Students",
                newName: "DeptID");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentDeptID",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentDeptID",
                table: "Students",
                column: "DepartmentDeptID");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentDeptID",
                table: "Students",
                column: "DepartmentDeptID",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentDeptID",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_DepartmentDeptID",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DepartmentDeptID",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "DeptID",
                table: "Students",
                newName: "DepartmentIDDeptID");

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentIDDeptID",
                table: "Students",
                column: "DepartmentIDDeptID");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentIDDeptID",
                table: "Students",
                column: "DepartmentIDDeptID",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
